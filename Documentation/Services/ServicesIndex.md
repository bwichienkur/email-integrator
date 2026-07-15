# Services Documentation Index

All services registered as **Scoped** in `Startup.ConfigureDependencies`.

---

## ActiveCampaignService

| Property | Value |
|----------|-------|
| **Interface** | `IActiveCampaignService` |
| **File** | `Core/Services/ActiveCampaignService.cs` |

**Responsibilities:** All ActiveCampaign REST API v3 interactions.

| Method | AC Endpoint | Purpose |
|--------|-------------|---------|
| `CreateContact` | POST `contacts` | Create contact from Lead |
| `UpdateContact` | PUT `contacts/{id}` | Update contact |
| `CreateEMSContact` | POST `contacts` | Create from ExternalIntegrationLead |
| `UpdateEMSContact` | PUT `contacts/{id}` | Update EMS contact |
| `IsDuplicateEmail` | GET `contacts?email=` | Duplicate detection |
| `AddContactToList` | POST `contactLists` | Subscribe (status=1) |
| `RemoveContactFromList` | POST `contactLists` | Unsubscribe (status=2) |
| `GetCustomFieldValues` | GET `fields` + DB | Build field value list |
| `SetCustomFieldValue` | POST `fieldValues` | Set single field |
| `SetMultipleCustomFieldValues` | PUT `contacts/{id}` | Bulk field update |

**Dependencies:** `IExternalIntegrationService`, `IExternalWebServiceRepository`, `IConfigurationService`, `ILoggingService`, `ICustomFieldValuesMapperFactory`, `IActiveCampaignInstitututionCustomFieldsRepository`

**Consumers:** Most workflow services

**External APIs:** ActiveCampaign (Api-Token auth)

**Retry policies:** None

**Caching:** None

**Logging:** Verbose request/response when `VerboseLogging=true`; always logs errors

**Error handling:** `InvalidWebServiceResponseException`, `FailedWebRequestException` (except HTTP 422 for duplicates)

**Issues:** Sync-over-async (`.Result`); ~540 lines (god class)

---

## EventGridService

| Property | Value |
|----------|-------|
| **Interface** | `IEventGridService` |

**Responsibilities:** Publish events to Azure Event Grid domain.

**Method:** `PushEvent(topic, eventType, data)` — wraps in `GenericEvent[]`, POSTs to configured URL.

**Auth:** Custom header from `EMSEventGridDomainAuthKey` + `EMSEventGridDomainAuthToken`

**Retry:** None

**Issues:** Sync-over-async; no retry on failure

---

## ExternalCorrespondentCreationService

**Responsibilities:** IS lead delivered → AC contact → `ExternalCorrespondentCreated` event

**Consumers:** `ExternalCorrespondentsController.Create`

**Key rule:** CMU duplicate → resubscribe list 11

---

## ExternalCorrespondentService

**Responsibilities:** EMS create/update/upsert external correspondents

**Consumers:** `ExternalCorrespondentsController` Upsert, CreateEMS, UpdateEMS

**Dependencies:** Includes `IInternalCorrespondentService`, `IInternalCorrespondentRetrievalService`

**Test coverage:** None

---

## InternalCorrespondentCreationService

**Responsibilities:** Persist correspondent after AC contact creation; publish internal created events

---

## InternalCorrespondentRetrievalService

**Responsibilities:** Read correspondents; throws `CorrespondentNotFoundException` on primary lookup

---

## InternalCorrespondentService

**Responsibilities:** Low-level correspondent create/update

**Note:** `IEventGridService` injected but unused

---

## LeadService

**Responsibilities:** Lead lookup facade

**Methods:** `GetLeadByISLeadId`, `GetLeadByEMSLeadId`, `GetLeadCorrespondentByInstitutionEmail`

---

## SubscriptionStagingService / SubscriptionService

**Staging:** Emit `ListSubscriptionStaged` per integration list

**Subscribe:** Execute AC list subscription

**Unsubscribe:** Remove from all integration lists by EMS lead ID

---

## CustomFieldValueStagingService / CustomFieldValueCreationService

**Staging:** Fetch fields → emit `CustomFieldValueStaged` per value

**Creation:** Apply single or bulk custom fields to AC

---

## CorrespondentService (Legacy)

**Responsibilities:** Full pipeline in one service — create, stage subscriptions, subscribe, stage fields, set values

**Uses different Event Grid topics** than refactored pipeline

---

## ActiveCampaignExternalIntegrationService

**Responsibilities:** Load integration config and EMS lead projections from repositories

**Note:** Missing integration logged as warning, not exception

---

## ExternalIntegrationListService

**Responsibilities:** Retrieve enabled lists for integration; returns empty list (not null) when none found

---

## ConfigurationService

**Responsibilities:** Typed config access from `IConfiguration`

**No caching**

---

## LoggingService

**Responsibilities:** Application log facade → `ILoggingRepository` → `email.ExternalIntegrationLog`

**Skips** empty/null messages

**Serializes** request/response objects to JSON for verbose logs

---

## Service Dependency Graph

```mermaid
graph TD
    subgraph controllers [Controllers]
        EC[ExternalCorrespondentsController]
        IC[InternalCorrespondentsController]
        SC[SubscriptionsController]
        CC[CustomFieldValuesController]
    end

    subgraph services [Core Services]
        ECC[ExternalCorrespondentCreationService]
        ECS[ExternalCorrespondentService]
        ICC[InternalCorrespondentCreationService]
        SS[SubscriptionStagingService]
        SUB[SubscriptionService]
        CFS[CustomFieldValueStagingService]
        CFC[CustomFieldValueCreationService]
        AC[ActiveCampaignService]
        EG[EventGridService]
        LS[LeadService]
        EIS[ActiveCampaignExternalIntegrationService]
    end

    subgraph repos [Repositories]
        LR[LeadRepository]
        CR[CorrespondentRepository]
        EIR[ActiveCampaignExternalIntegrationRepository]
        EWR[ExternalWebServiceRepository]
    end

    EC --> ECC
    EC --> ECS
    IC --> ICC
    SC --> SS
    SC --> SUB
    CC --> CFS
    CC --> CFC

    ECC --> LS
    ECC --> EIS
    ECC --> AC
    ECC --> EG
    ECS --> AC
    ECS --> EG
    ICC --> CR
    ICC --> EG
    SS --> SUB
    CFS --> AC
    CFC --> AC
    AC --> EWR
    AC --> EIS
    EG --> EWR
    LS --> LR
    EIS --> EIR
```
