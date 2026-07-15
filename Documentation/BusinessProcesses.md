# 7. Business Logic Documentation

This document describes every major business process in the Email Marketing Integrator, with inputs, outputs, validation, rules, edge cases, failure handling, related classes, and sequence diagrams.

---

## Process 1: IS Lead Delivered — Create External Correspondent

### Purpose
When an IS (Information Systems) lead is delivered to EMS, create a contact in the institution's ActiveCampaign account.

### Trigger
Event Grid → `POST /api/ExternalCorrespondents/Create` with `LeadDeliveredEvent[]`

### Inputs
| Field | Type | Source |
|-------|------|--------|
| `Data.ISLeadId` | `decimal` | Event payload |

### Outputs
| Outcome | Event Published | HTTP Response |
|---------|-----------------|---------------|
| New AC contact created | `ExternalCorrespondentCreated` on topic `emailmarketingintegrator` | 201, `{"Successful":true}` |
| Duplicate email (institution 149 only) | `ListSubscriptionStaged` with list ID **11** | 201, `{"Successful":true}` |
| No integration configured | None | 200, `{"Successful":false}` |
| AC API failure | None | 500 (exception) |

### Validation
- Event and `Data` must not be null → `ArgumentNullException`
- Lead must exist → `LeadNotFoundException` from `LeadService`

### Business Rules
1. External integration looked up by `lead.InstitutionId`
2. If no enabled integration → skip silently, return `false`
3. ActiveCampaign contact created via POST `/api/3/contacts`
4. Duplicate detection: response contains `"duplicate"` AND `InstitutionId == 149` → resubscribe existing correspondent to list 11

**Evidence:**

```30:62:EmailMarketingIntegrator/EDDY.IS.EmailMarketingIntegrator.Core/Services/ExternalCorrespondentCreationService.cs
        public bool CreateExternalCorrespondent(LeadDeliveredEvent leadDeliveredEvent)
        {
            // ...
            IExternalIntegration externalIntegration = _externalIntegrationService.GetExternalIntegrationByInstitutionId(lead.InstitutionId);

            if (externalIntegration != null)
            {
                bool subscribeExistingLead = false; 
                int externalCorrespondentId = _activeCampaignService.CreateContact(lead, out subscribeExistingLead);
                if (externalCorrespondentId > 0)
                {
                    successful = true;
                    PushEvent(externalCorrespondentId, lead.LeadId, externalIntegration.ExternalIntegrationId);
                }
                else if (subscribeExistingLead)
                {
                    successful = true;
                    Correspondent existingCorrespondent = _leadService.GetLeadCorrespondentByInstitutionEmail(lead.InstitutionId, lead.Email);
                    PushSubscribeExistingLeadEvent(existingCorrespondent.CorrespondentId, 11);
                }
            }
            return successful;
        }
```

### Edge Cases
- **Duplicate email non-CMU institutions:** Treated as failure (`FailedWebRequestException`), not resubscribe
- **Existing correspondent lookup fails:** Would throw if `existingCorrespondent` is null (no null check — **potential bug**, confidence: high)

### Failure Handling
- AC HTTP errors (except 422 duplicate for CMU): `FailedWebRequestException`
- Null HTTP response: `InvalidWebServiceResponseException`
- Unhandled exceptions: logged via `NetCoreLogger.LogException`, HTTP 500 empty body

### Related Classes
`ExternalCorrespondentCreationService`, `LeadService`, `ActiveCampaignExternalIntegrationService`, `ActiveCampaignService`, `EventGridService`

### Related Database Tables
- `Lead` (read)
- `email.ExternalIntegration` + `email.ActiveCampaignIntegrationDetail` (read)
- `email.Correspondent` (read for duplicate path)

### Sequence Diagram

```mermaid
sequenceDiagram
    participant EG as Event Grid
    participant API as ExternalCorrespondentsController
    participant Svc as ExternalCorrespondentCreationService
    participant Lead as LeadService
    participant Int as ExternalIntegrationService
    participant AC as ActiveCampaignService
    participant EGOut as EventGridService

    EG->>API: POST LeadDeliveredEvent[]
    API->>Svc: CreateExternalCorrespondent(event)
    Svc->>Lead: GetLeadByISLeadId(ISLeadId)
    Lead-->>Svc: Lead
    Svc->>Int: GetExternalIntegrationByInstitutionId
    Int-->>Svc: IExternalIntegration
    Svc->>AC: CreateContact(lead)
    AC-->>Svc: contactId / subscribeExistingEmail
    alt contactId > 0
        Svc->>EGOut: PushEvent ExternalCorrespondentCreated
    else subscribeExistingEmail
        Svc->>Lead: GetLeadCorrespondentByInstitutionEmail
        Svc->>EGOut: PushEvent ListSubscriptionStaged (list 11)
    end
    API-->>EG: {"Successful": true}
```

---

## Process 2: Create Internal Correspondent

### Purpose
Persist the mapping between EMS `LeadId` and ActiveCampaign `ExternalCorrespondentId` after external contact creation.

### Trigger
`POST /api/InternalCorrespondents/Create` with `ExternalCorrespondentCreatedEvent[]`

### Inputs
| Field | Type |
|-------|------|
| `Data.ExternalCorrespondentId` | `int` |
| `Data.LeadId` | `long` |
| `Data.ExternalIntegrationId` | `int` |

### Outputs
- DB insert into `email.Correspondent`
- Event: `InternalCorrespondentCreated` with `CorrespondentId`

### Validation
- Event/Data null → `ArgumentNullException`

### Business Rules
1. Insert correspondent with lead ID, external contact ID, integration ID
2. On success (CorrespondentId > 0), publish `InternalCorrespondentCreated`
3. On failure, log error, return `false`

### Related Classes
`InternalCorrespondentCreationService`, `CorrespondentRepository`, `EventGridService`

### Related Database Tables
- `email.Correspondent` (insert)

---

## Process 3: Stage List Subscriptions

### Purpose
After internal correspondent creation, emit one Event Grid event per ActiveCampaign list configured for the integration.

### Trigger
`POST /api/Subscriptions/StageListSubscriptions` with `InternalCorrespondentCreatedEvent[]`

### Inputs
| Field | Type |
|-------|------|
| `Data.CorrespondentId` | `int` |

### Outputs
- N × `ListSubscriptionStaged` events (one per enabled list)

### Business Rules
1. Load correspondent by ID
2. Load all enabled lists for correspondent's `ExternalIntegrationId`
3. Push `ListSubscriptionStaged` for each list with `{CorrespondentId, ListId}`

### Related Classes
`SubscriptionStagingService`, `InternalCorrespondentRetrievalService`, `ExternalIntegrationListService`, `EventGridService`

### Related Database Tables
- `email.Correspondent` (read)
- `email.ExternalIntegrationList` (read, `IsEnabled = true`)

---

## Process 4: Subscribe Contact to List

### Purpose
Add ActiveCampaign contact to a marketing list.

### Trigger
`POST /api/Subscriptions/SubscribeToList` with `ListSubscriptionStagedEvent[]`

### Inputs
| Field | Type |
|-------|------|
| `Data.CorrespondentId` | `int` |
| `Data.ListId` | `int` |

### Outputs
- ActiveCampaign POST `contactLists` with status `1` (subscribed)

### Business Rules
1. Load correspondent → get `ExternalCorrespondentId`
2. Load integration → get AC account credentials
3. POST to ActiveCampaign with list ID and contact ID

### Related Classes
`SubscriptionService`, `ActiveCampaignService`

---

## Process 5: Stage Custom Field Values

### Purpose
After internal correspondent creation, fetch institution custom fields and emit one event per field value.

### Trigger
`POST /api/CustomFieldValues/StageCustomFieldValues` with `InternalCorrespondentCreatedEvent[]`

### Business Rules
1. Load correspondent
2. Call `ActiveCampaignService.GetCustomFieldValues(correspondent)`:
   - Fetch AC field definitions (GET `/fields`)
   - Load institution custom fields from SQL view or stored procedure
   - Map via `CustomFieldValuesMapperFactory`
3. Push `CustomFieldValueStaged` per mapped value

### Institution Routing (Custom Fields from DB)

| Institution ID | Enum | SQL View |
|----------------|------|----------|
| 138 | EvergladesUniversity | `email.VW_EvergladesActiveCampaignCustomFieldValues` |
| 139 | CHCP | `email.VW_CHCPActiveCampaignCustomFieldValues` |
| 140 | PostUniversity | `email.VW_PostActiveCampaignCustomFieldValues` |
| Other | — | Stored procedure via `CreateSPName`/`UpdateSPName` on `ExternalIntegration` |

**Evidence:** `ActiveCampaignInstitututionCustomFieldsRepository.cs`

### Mapper Factory Routing (AC field title → value)

| Institution ID | Mapper |
|----------------|--------|
| 138 | `EvergladesCustomFieldValuesMapper` |
| 139 | `CHCPCustomFieldValuesMapper` |
| All others | `DynamicCustomFieldValuesMapper` |

**Evidence:** `CustomFieldValuesMapperFactory.cs` — Post University (140) uses Dynamic, not `PostCustomFieldValuesMapper`.

---

## Process 6: Set Single Custom Field Value

### Purpose
Apply one custom field value to an ActiveCampaign contact.

### Trigger
`POST /api/CustomFieldValues/SetCustomFieldValue` with `CustomFieldValueStagedEvent[]`

### Inputs
| Field | Type |
|-------|------|
| `Data.ExternalIntegrationId` | `int` |
| `Data.ExternalCorrespondentId` | `int` |
| `Data.FieldId` | `int` |
| `Data.Value` | `string` |

### Outputs
- ActiveCampaign POST `fieldValues`

---

## Process 7: Set Multiple Custom Field Values (Bulk)

### Purpose
Update all custom fields on a contact in one ActiveCampaign PUT request (EMS path).

### Trigger
`POST /api/CustomFieldValues/SetMultipleCustomFieldValues` with `SetMultipleCustomFieldValuesEvent[]`

### Inputs
| Field | Type |
|-------|------|
| `Data.ExternalIntegrationId` | `int` |
| `Data.EMSLeadId` | `long` |
| `Data.ActionType` | `ActionType` enum (Create=1, Update=2, Upsert=3) |

### Business Rules
1. Load `ExternalIntegrationLead` from view `email.VW_ExternalIntegrationLead`
2. Select SP name: `CreateSPName` if ActionType=Create, else `UpdateSPName`
3. Execute SP via `GenericRepository.GetDynamicSPResult(spName, emsLeadId)`
4. Map dynamic results via `DynamicCustomFieldValuesMapper`
5. PUT contact with all field values

### Related Database Objects
- View: `email.VW_ExternalIntegrationLead`
- Stored procedures: names stored in `email.ExternalIntegration.CreateSPName` / `UpdateSPName`

---

## Process 8: EMS Lead Create External Correspondent

### Purpose
Create ActiveCampaign contact from EMS-native lead ID (not IS lead ID).

### Trigger
`POST /api/ExternalCorrespondents/CreateEMS` with `EMSLeadEvent[]`

### Business Rules
1. Load lead via `GetExternalIntegrationLead(emsLeadId)` from view
2. Check duplicate email via ActiveCampaign GET contacts?email=
3. If duplicate → update path; else create EMS contact
4. Publish `EMSExternalCorrespondentCreated` or handle update flow

### Related Classes
`ExternalCorrespondentService`, `ActiveCampaignService`

---

## Process 9: EMS Lead Update External Correspondent

### Trigger
`POST /api/ExternalCorrespondents/UpdateEMS` with `EMSLeadEvent[]`

Updates existing AC contact; publishes `EMSExternalCorrespondentUpdated`.

---

## Process 10: IS Lead Upsert

### Trigger
`POST /api/ExternalCorrespondents/Upsert` with `LeadDeliveredUpsertEvent[]`

Creates or updates AC contact based on duplicate detection and existing correspondent records.

---

## Process 11: Unsubscribe by EMS Lead ID

### Trigger
`POST /api/Subscriptions/UnsubscribeByEMSLeadId` with `UnsubscribeByEMSLeadIdEvent[]`

### Business Rules
1. Find correspondent by EMS lead ID
2. Load all integration lists
3. Remove contact from each list (AC status `2` = unsubscribed)

---

## Process 12: Legacy Monolithic Correspondent Pipeline

### Purpose
Original all-in-one workflow still exposed on `CorrespondentsController`.

### Steps (chained via separate Event Grid topics)
1. `Create` — IS lead → AC contact → `CorrespondentCreated` (topic: `externalemailcorrespondent`)
2. `StageListSubscriptions` — stage lists (topic: `externalemaillist`)
3. `SubscribeToList` — subscribe (topic: `externalemaillist`)
4. `StageCustomFieldValues` — after `SubscribedToList` event
5. `SetCustomFieldValue` — apply fields (topic: `activecampaigncustomfieldvalue`)

**Evidence:** `CorrespondentService.cs`, `EventGridTopics.cs`

### Why Two Pipelines Exist
The refactored pipeline (`ExternalCorrespondents` → `InternalCorrespondents` → `Subscriptions` + `CustomFieldValues`) uses topic `emailmarketingintegrator` and finer-grained events. Legacy pipeline uses three separate topics. Both appear active.

**Confidence:** High for existence; medium for deprecation timeline (no comments indicate legacy is retired).

---

## Process 13: Event Grid Subscription Validation

### Trigger
Any HTTP request with Event Grid validation payload

### Behavior
Middleware reads body, extracts `ValidationCode`, returns `{"ValidationResponse":"<code>"}` without hitting controllers.

**Evidence:** `EventGridHandshakeMiddleware.cs`

---

## Cross-Process Business Rules Summary

| Rule | Detail |
|------|--------|
| Institution-specific AC accounts | `AccountName` + `APIKey` per `ExternalIntegrationId` |
| Enabled integrations only | Queries filter `IsEnabled = true` |
| Empty custom field values | Skipped when `SendEmptyValues = false` on integration |
| Event processing | Only first event in array processed |
| Success semantics | `false` returns HTTP 200 (not 4xx) in most endpoints |
| AC auth header | `Api-Token: {APIKey}` |
| AC URL template | `https://{account}.api-us1.com/api/3/{endpoint}` |
