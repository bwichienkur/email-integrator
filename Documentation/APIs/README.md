# API Documentation Index

All endpoints are **POST** only. No GET, PUT, PATCH, or DELETE endpoints exist.

**Base URL pattern:** `/api/{Controller}/{Action}`

**Authentication:** None (see [Security/Authentication.md](../Security/Authentication.md))

**Common request format:** JSON array of Azure Event Grid-style events. Only **`events[0]`** is processed.

**Common success response:** HTTP 200 or 201 with body `"{"Successful":true}"` (JSON serialized as string).

**Common error response:** HTTP 500 with empty body; exception logged to EddyLogging DB.

---

## Endpoint Summary

| # | Controller | Action | Route |
|---|------------|--------|-------|
| 1 | ExternalCorrespondents | Create | `/api/ExternalCorrespondents/Create` |
| 2 | ExternalCorrespondents | Upsert | `/api/ExternalCorrespondents/Upsert` |
| 3 | ExternalCorrespondents | CreateEMS | `/api/ExternalCorrespondents/CreateEMS` |
| 4 | ExternalCorrespondents | UpdateEMS | `/api/ExternalCorrespondents/UpdateEMS` |
| 5 | InternalCorrespondents | Create | `/api/InternalCorrespondents/Create` |
| 6 | InternalCorrespondents | CreateEMS | `/api/InternalCorrespondents/CreateEMS` |
| 7 | Subscriptions | StageListSubscriptions | `/api/Subscriptions/StageListSubscriptions` |
| 8 | Subscriptions | SubscribeToList | `/api/Subscriptions/SubscribeToList` |
| 9 | Subscriptions | UnsubscribeByEMSLeadId | `/api/Subscriptions/UnsubscribeByEMSLeadId` |
| 10 | CustomFieldValues | StageCustomFieldValues | `/api/CustomFieldValues/StageCustomFieldValues` |
| 11 | CustomFieldValues | SetCustomFieldValue | `/api/CustomFieldValues/SetCustomFieldValue` |
| 12 | CustomFieldValues | SetMultipleCustomFieldValues | `/api/CustomFieldValues/SetMultipleCustomFieldValues` |
| 13 | Correspondents | Create | `/api/Correspondents/Create` |
| 14 | Correspondents | StageListSubscriptions | `/api/Correspondents/StageListSubscriptions` |
| 15 | Correspondents | SubscribeToList | `/api/Correspondents/SubscribeToList` |
| 16 | Correspondents | StageCustomFieldValues | `/api/Correspondents/StageCustomFieldValues` |
| 17 | Correspondents | SetCustomFieldValue | `/api/Correspondents/SetCustomFieldValue` |

See individual endpoint docs in this folder.

## Event Grid Handshake

**Applies to:** All routes (middleware level)

When Event Grid sends a subscription validation request containing `data.validationCode`, the middleware responds:

```json
{"ValidationResponse":"<validationCode>"}
```

**Evidence:** `EventGridHandshakeMiddleware.cs`

## Swagger

- UI: `/` (application root)
- OpenAPI JSON: `/swagger/v1/swagger.json`
- Title: "Email Integrator API"
