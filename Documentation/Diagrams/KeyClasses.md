# Key Class Documentation

Selected important classes with purpose, responsibilities, collaborators, lifecycle, patterns, thread safety, issues, and method summaries.

---

## ActiveCampaignService

| Attribute | Value |
|-----------|-------|
| **File** | `Core/Services/ActiveCampaignService.cs` |
| **Interface** | `IActiveCampaignService` |
| **Lifetime** | Scoped |

**Purpose:** Central integration point for all ActiveCampaign REST API v3 operations.

**Responsibilities:**
- Build AC API URLs from config template + account name
- Serialize/deserialize JSON request/response bodies
- Handle HTTP errors and duplicate email edge case
- Orchestrate custom field retrieval (AC fields + DB institution data + mapper factory)

**Collaborators:** `IExternalIntegrationService`, `IExternalWebServiceRepository`, `IConfigurationService`, `ILoggingService`, `ICustomFieldValuesMapperFactory`, `IActiveCampaignInstitututionCustomFieldsRepository`

**Patterns:** Facade, Template Method (URL building)

**Thread safety:** Not thread-safe; one instance per request (Scoped)

**Issues:** Sync-over-async; god class; hardcoded institution 149

**Methods summary:**

| Method | Complexity | Description |
|--------|------------|-------------|
| `CreateContact` | Medium | POST contact; duplicate detection for CMU |
| `UpdateContact` | Low | PUT contact by ID |
| `CreateEMSContact` | Low | POST from ExternalIntegrationLead |
| `UpdateEMSContact` | Low | PUT from ExternalIntegrationLead |
| `IsDuplicateEmail` | Low | GET contacts by email |
| `AddContactToList` | Low | POST contactLists status=1 |
| `RemoveContactFromList` | Low | POST contactLists status=2 |
| `GetCustomFieldValues` | High | Multi-step field retrieval and mapping |
| `SetCustomFieldValue` | Low | POST single fieldValue |
| `SetMultipleCustomFieldValues` | Medium | PUT contact with all fields |

---

## EventGridService

| Attribute | Value |
|-----------|-------|
| **File** | `Core/Services/EventGridService.cs` |
| **Interface** | `IEventGridService` |

**Purpose:** Publish events to Azure Event Grid domain.

**Responsibilities:** Wrap payload in event envelope; POST to configured URL with auth header; return success boolean.

**Collaborators:** `IExternalWebServiceRepository`, `IConfigurationService`, `ILoggingService`

**Issues:** Sync-over-async; no retry; no outbox

**Methods:**

| Method | Complexity |
|--------|------------|
| `PushEvent(topic, type, data)` | Low |
| `CreateEventGridRequest` (private) | Low |

---

## ExternalCorrespondentCreationService

**Purpose:** Entry point for IS lead delivered events — creates AC contact and publishes next pipeline event.

**Key business rule:** CMU duplicate → resubscribe list 11

**Issues:** Hardcoded list ID; no null check on existingCorrespondent in duplicate path

---

## CorrespondentService (Legacy)

**Purpose:** Monolithic pipeline orchestrator for IS lead → AC contact → subscriptions → custom fields.

**Collaborators:** 7 dependencies including all major services

**Issues:** Duplicates refactored pipeline; uses different Event Grid topics

**Methods:**

| Method | Pipeline Step |
|--------|---------------|
| `CreateCorrespondent` | Create AC contact + DB correspondent |
| `StageCorrespondentSubscriptions` | Stage list events |
| `AddCorrespondentToList` | Subscribe to list |
| `StageCorrespondentCustomFieldValues` | Stage field events |
| `SetCorrespondentCustomFieldValue` | Apply single field |

---

## EMSContext

| Attribute | Value |
|-----------|-------|
| **File** | `Data/Context/EMSContext.cs` |
| **Lifetime** | Transient |

**Purpose:** EF Core DbContext for EMS database.

**Responsibilities:** Map 6 tables + 4 views in `email` schema; configure relationships and column types.

**Patterns:** Database-first scaffold; partial class for connection string guard

**Issues:** Transient lifetime; keyless entities for some tables

---

## GenericRepository

**Purpose:** Dynamic stored procedure execution and external integration lead view lookup.

**Key method:** `GetDynamicSPResult(string commandText, int emsLeadId)` — ADO.NET with `@leadId` parameter, returns last row as `dynamic`.

**Issues:** Only last row returned if SP returns multiple; SP name from DB config (admin-controlled)

---

## CustomFieldValuesMapperFactory

**Purpose:** Select institution-specific mapper for AC custom field values.

**Pattern:** Factory + Strategy

**Issue:** Post University (140) not given dedicated mapper despite implementation existing

---

## EventGridHandshakeMiddleware

**Purpose:** Handle Azure Event Grid subscription validation.

**Lifecycle:** Singleton middleware in pipeline; runs on every request.

**Behavior:** Reads body; if ValidationCode present, short-circuit with response; else pass through.

**Issue:** No `Content-Type` header set on validation response

---

## BaseCustomFieldValuesMapper (Abstract)

**Purpose:** Map AC field titles to IDs; build value objects.

**Pattern:** Template Method

**Key logic:** `BuildCustomFieldMap()` creates dictionary from AC field `Title` (trimmed) → `Id`. Only adds values when field ID found.

---

## ExternalWebServiceRepository

**Purpose:** HTTP adapter for external API calls.

**Methods:** `PostAsync`, `PutAsync`, `GetAsync` — sets authorization header from request DTO.

**Note:** Lives in Data project but is not data access — architectural misplacement.

---

For full service catalog see [Services/ServicesIndex.md](../Services/ServicesIndex.md).

For entity details see [Entities/EntitiesIndex.md](../Entities/EntitiesIndex.md).
