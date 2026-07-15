# InternalCorrespondents, Subscriptions, CustomFieldValues, Correspondents APIs

## InternalCorrespondents

### POST /api/InternalCorrespondents/Create

| Property | Value |
|----------|-------|
| **Service** | `IInternalCorrespondentCreationService.CreateInternalCorrespondent` |
| **Request event** | `ExternalCorrespondentCreatedEvent[]` |

**Request data fields:**
| Field | Type | Description |
|-------|------|-------------|
| `externalCorrespondentId` | int | ActiveCampaign contact ID |
| `leadId` | long | EMS lead ID |
| `externalIntegrationId` | int | Integration config ID |

**Response:** 201 on success, 500 on exception

**Business logic:** Insert `email.Correspondent` row; publish `InternalCorrespondentCreated`.

---

### POST /api/InternalCorrespondents/CreateEMS

| Property | Value |
|----------|-------|
| **Service** | `IInternalCorrespondentCreationService.CreateEMSInternalCorrespondent` |
| **Request event** | `EMSExternalCorrespondentCreatedEvent[]` |

Same data fields as Create. Publishes `EMSInternalCorrespondentCreated` with `ActionType.Create`.

---

## Subscriptions

### POST /api/Subscriptions/StageListSubscriptions

| Property | Value |
|----------|-------|
| **Service** | `ISubscriptionStagingService.StageSubscriptions` |
| **Request event** | `InternalCorrespondentCreatedEvent[]` |
| **Data field** | `correspondentId` (int) |

**Business logic:** Load correspondent → load integration lists → push N × `ListSubscriptionStaged` events.

**Response:** 200 with `Successful: true/false`

---

### POST /api/Subscriptions/SubscribeToList

| Property | Value |
|----------|-------|
| **Service** | `ISubscriptionService.SubscribeToList` |
| **Request event** | `ListSubscriptionStagedEvent[]` |

**Data fields:**
| Field | Type |
|-------|------|
| `correspondentId` | int |
| `listId` | int |

**Business logic:** ActiveCampaign POST contactLists (status=1 subscribed).

---

### POST /api/Subscriptions/UnsubscribeByEMSLeadId

| Property | Value |
|----------|-------|
| **Service** | `ISubscriptionService.UnsubscribeByEMSLeadId` |
| **Request event** | `UnsubscribeByEMSLeadIdEvent[]` |
| **Data field** | `emsLeadId` (long) |

**Business logic:** Find correspondent → remove from all integration lists (AC status=2).

---

## CustomFieldValues

### POST /api/CustomFieldValues/StageCustomFieldValues

| Property | Value |
|----------|-------|
| **Service** | `ICustomFieldValueStagingService.StageCustomFieldValues` |
| **Request event** | `InternalCorrespondentCreatedEvent[]` |
| **Data field** | `correspondentId` (int) |

**Business logic:** Fetch AC field defs + institution custom fields → push `CustomFieldValueStaged` per value.

---

### POST /api/CustomFieldValues/SetCustomFieldValue

| Property | Value |
|----------|-------|
| **Service** | `ICustomFieldValueCreationService.SetCustomFieldValue` |
| **Request event** | `CustomFieldValueStagedEvent[]` |

**Data fields:**
| Field | Type |
|-------|------|
| `externalIntegrationId` | int |
| `externalCorrespondentId` | int |
| `fieldId` | int |
| `value` | string |

**Response:** 201 on success

**Business logic:** ActiveCampaign POST fieldValues.

---

### POST /api/CustomFieldValues/SetMultipleCustomFieldValues

| Property | Value |
|----------|-------|
| **Service** | `ICustomFieldValueCreationService.SetMultipleCustomFieldValues` |
| **Request event** | `SetMultipleCustomFieldValuesEvent[]` |

**Data fields:**
| Field | Type |
|-------|------|
| `externalIntegrationId` | int |
| `emsLeadId` | long |
| `actionType` | int (1=Create, 2=Update, 3=Upsert) |

**Business logic:** Execute institution SP → map dynamic fields → ActiveCampaign PUT contact with all fields.

---

## Correspondents (Legacy Pipeline)

All endpoints delegate to `ICorrespondentService`. Uses **different Event Grid topics** than refactored pipeline.

| Action | Route | Service Method | Publishes |
|--------|-------|----------------|-----------|
| Create | `/api/Correspondents/Create` | `CreateCorrespondent` | `CorrespondentCreated` → topic `externalemailcorrespondent` |
| StageListSubscriptions | `/api/Correspondents/StageListSubscriptions` | `StageCorrespondentSubscriptions` | `ListSubscriptionStaged` → topic `externalemaillist` |
| SubscribeToList | `/api/Correspondents/SubscribeToList` | `AddCorrespondentToList` | `SubscribedToList` → topic `externalemaillist` |
| StageCustomFieldValues | `/api/Correspondents/StageCustomFieldValues` | `StageCorrespondentCustomFieldValues` | `CustomFieldValueStaged` → topic `activecampaigncustomfieldvalue` |
| SetCustomFieldValue | `/api/Correspondents/SetCustomFieldValue` | `SetCorrespondentCustomFieldValue` | *(none — terminal step)* |

**Request events:** `ISLeadEvent[]`, `CorrespondentEvent[]`, `ListSubscriptionStagedEvent[]`, `SubscribedToListEvent[]`, `CustomFieldValueStagedEvent[]` respectively.

**Note:** This pipeline creates AC contact AND internal correspondent in one step (`CreateCorrespondent`), unlike the refactored split.
