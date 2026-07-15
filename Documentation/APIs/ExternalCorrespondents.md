# ExternalCorrespondents API

## POST /api/ExternalCorrespondents/Create

| Property | Value |
|----------|-------|
| **Method** | POST |
| **Authentication** | None |
| **Service** | `IExternalCorrespondentCreationService.CreateExternalCorrespondent` |

### Request

```json
[
  {
    "topic": "string",
    "subject": "string",
    "id": "string",
    "eventType": "LeadDelivered",
    "eventTime": "2026-01-01T00:00:00Z",
    "data": {
      "isLeadId": 12345.0
    }
  }
]
```

**Key field:** `data.isLeadId` (decimal) — IS lead identifier

### Response

| Status | Body | Condition |
|--------|------|-----------|
| 201 | `"{"Successful":true}"` | AC contact created or duplicate resubscribe (CMU) |
| 200 | `"{"Successful":false}"` | No integration or AC failure without exception |
| 500 | *(empty)* | Unhandled exception |

### Validation
- Null event/data → 500 (`ArgumentNullException`)

### Business Logic
1. Load lead by IS lead ID
2. Find external integration for institution
3. Create ActiveCampaign contact
4. Publish `ExternalCorrespondentCreated` or `ListSubscriptionStaged` (duplicate path)

### Dependencies
`LeadService`, `ActiveCampaignExternalIntegrationService`, `ActiveCampaignService`, `EventGridService`, `LoggingService`

---

## POST /api/ExternalCorrespondents/Upsert

| Property | Value |
|----------|-------|
| **Service** | `IExternalCorrespondentService.UpsertExternalCorrespondent` |

### Request

```json
[{ "data": { "isLeadId": 12345.0 } }]
```

Event type: `LeadDeliveredUpsertEvent`

### Business Logic
Create or update AC contact based on duplicate detection and existing correspondent records.

---

## POST /api/ExternalCorrespondents/CreateEMS

| Property | Value |
|----------|-------|
| **Service** | `IExternalCorrespondentService.CreateEMSExternalCorrespondent` |

### Request

```json
[{ "data": { "emsLeadId": 98765 } }]
```

Event type: `EMSLeadEvent`

### Business Logic
1. Load `ExternalIntegrationLead` from DB view
2. Check duplicate email in ActiveCampaign
3. Create contact or handle duplicate
4. Publish `EMSExternalCorrespondentCreated`

---

## POST /api/ExternalCorrespondents/UpdateEMS

| Property | Value |
|----------|-------|
| **Service** | `IExternalCorrespondentService.UpdateEMSExternalCorrespondent` |

### Request

```json
[{ "data": { "emsLeadId": 98765 } }]
```

### Business Logic
Update existing AC contact; publish `EMSExternalCorrespondentUpdated`.
