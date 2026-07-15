# Integrations

## ActiveCampaign API v3

| Property | Value |
|----------|-------|
| **Purpose** | Email marketing platform — contacts, lists, custom fields |
| **Base URL** | `https://{accountName}.api-us1.com/api/3/{endpoint}` |
| **Config** | `ActiveCampaignBaseAPIUrl` template |
| **Authentication** | `Api-Token: {APIKey}` header per integration |
| **Implementation** | `ActiveCampaignService` via `ExternalWebServiceRepository` |

### Endpoints Used

| Operation | Method | Path |
|-----------|--------|------|
| Create contact | POST | `contacts` |
| Update contact | PUT | `contacts/{id}` |
| Get contact by email | GET | `contacts?email={email}` |
| Subscribe to list | POST | `contactLists` |
| Unsubscribe from list | POST | `contactLists` (status=2) |
| Get field definitions | GET | `fields` |
| Set field value | POST | `fieldValues` |
| Bulk update contact+fields | PUT | `contacts/{id}` |

### Retry Logic
**None.** Failed requests throw `FailedWebRequestException` (except HTTP 422 duplicate handling).

### Failure Handling
- Null response → `InvalidWebServiceResponseException`
- HTTP 4xx/5xx → `FailedWebRequestException` (logged)
- HTTP 422 with "duplicate" + institution 149 → resubscribe path instead of throw

### Data Mapping
- Lead → `ActiveCampaignContact` (FirstName, LastName, Email, Phone)
- Institution fields → `ActiveCampaignCustomFieldValue[]` via mapper factory
- JSON serialization: camelCase (`CamelCasePropertyNamesContractResolver`)

### Rate Limits
**Not handled in code.** ActiveCampaign rate limits assumed handled by Event Grid retry + manual reprocessing.

**Confidence:** Medium — AC rate limits not documented in codebase.

---

## Azure Event Grid

| Property | Value |
|----------|-------|
| **Purpose** | Event choreography — inbound webhooks and outbound event publishing |
| **Inbound** | HTTP POST to API controller endpoints |
| **Outbound URL** | `EMSEventGridDomainUrl` |
| **Authentication** | Header: `{EMSEventGridDomainAuthKey}: {EMSEventGridDomainAuthToken}` |
| **Implementation** | Inbound: controllers; Outbound: `EventGridService` |

### Event Envelope (Outbound)

```json
[{
  "subject": "BusinessDivision/EMS",
  "id": "<guid>",
  "eventType": "<EventGridEventTypes constant>",
  "eventTime": "<ISO8601>",
  "dataVersion": "1",
  "metadataVersion": "1",
  "data": { }
}]
```

Topic passed as query parameter: `?topic={topicName}`

### Topics

| Constant | Value | Used By |
|----------|-------|---------|
| `EmailMarketingIntegratorTopic` | `emailmarketingintegrator` | Refactored pipeline |
| `CorrespondentTopic` | `externalemailcorrespondent` | Legacy pipeline |
| `ListTopic` | `externalemaillist` | Legacy pipeline |
| `CustomFieldValueTopic` | `activecampaigncustomfieldvalue` | Legacy pipeline |

### Retry Logic
**Outbound:** None in application. Returns `true`/`false` based on HTTP status.
**Inbound:** Event Grid retries failed webhook deliveries per Azure defaults.

### Sequence — Outbound Publish

```mermaid
sequenceDiagram
    participant Svc as EventGridService
    participant HTTP as ExternalWebServiceRepository
    participant EG as Azure Event Grid

    Svc->>Svc: CreateEventGridRequest(topic, type, data)
    Svc->>HTTP: PostAsync(request)
    HTTP->>EG: POST /api/events?topic=...
    EG-->>HTTP: 200/4xx/5xx
    HTTP-->>Svc: ExternalWebServiceResponse
    alt Success
        Svc->>Svc: Log info
    else Failure
        Svc->>Svc: Log error
    end
```

---

## EMS SQL Server

| Property | Value |
|----------|-------|
| **Purpose** | Lead data, integration config, correspondent mappings, custom field views |
| **Connection** | `ConnectionStrings:EMSConnection` |
| **Access** | EF Core (`EMSContext`) + ADO.NET (stored procedures) |
| **Schema** | Primarily `email` schema |

See [Database/DatabaseOverview.md](../Database/DatabaseOverview.md).

---

## EddyLogging SQL Server

| Property | Value |
|----------|-------|
| **Purpose** | Exception logging from API controllers |
| **Connection** | `ConnectionStrings:EddyLoggingConnection` |
| **Package** | `EDDY.IS.NetCoreLogging` v1.0.1 |
| **Implementation** | `NetCoreLogger.LogException()` in controller catch blocks |

Separate from `ILoggingService` which writes to `email.ExternalIntegrationLog`.

---

## Nexus SQL Server

| Property | Value |
|----------|-------|
| **Status** | **Configured but unused** |
| **Connection** | `ConnectionStrings:NexusConnection` |

**Confidence:** High — no code references found.

---

## Integration Configuration (Per Institution)

Stored in EMS database:

```
ExternalIntegration (InstitutionId, IsEnabled, CreateSPName, UpdateSPName, SendEmptyValues)
  └── ActiveCampaignIntegrationDetail (AccountName, APIKey)
  └── ExternalIntegrationList (ExternalListId, IsEnabled)
```

Managed by operations/DBAs, not by this application's admin UI.
