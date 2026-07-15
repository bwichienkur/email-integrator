# Code Quality Review

## Code Smells

| Smell | Location | Description |
|-------|----------|-------------|
| Sync-over-async | `ActiveCampaignService`, `EventGridService` | `.Result` on Task |
| God class | `ActiveCampaignService.cs` (~540 lines) | All AC API methods in one class |
| Feature envy | Controllers | Only serialize/deserialize; acceptable for thin controllers |
| Magic numbers | `ExternalCorrespondentCreationService:59`, `ActiveCampaignService:68` | List ID 11, Institution 149 |
| Dead code | `ExternalIntegrationNotFoundException` | Defined, never thrown |
| Unused injection | `InternalCorrespondentService`, `SubscriptionService` | `IEventGridService` injected but unused |
| Duplicate code | All controllers | Identical try/catch/response pattern |
| Misleading names | `LoggingRepository.LogMessageAsync` | Synchronous method |

---

## God Classes

| Class | Lines (approx) | Recommendation |
|-------|------------------|----------------|
| `ActiveCampaignService` | ~540 | Split into ContactService, ListService, FieldService |
| `CorrespondentService` | ~300+ | Deprecate in favor of refactored pipeline |
| `EMSContext.OnModelCreating` | ~300+ | Acceptable for scaffold-generated code |

---

## Long Methods

| Method | Class | Concern |
|--------|-------|---------|
| `GetCustomFieldValues` | ActiveCampaignService | Multi-step: fetch fields, load institution data, map |
| `CreateContact` / duplicate handling | ActiveCampaignService | Branching logic |
| `GetActiveCampaignInstitutionCustomFields` | ActiveCampaignInstitututionCustomFieldsRepository | Institution switch |

---

## Duplicated Logic

| Duplication | Files |
|-------------|-------|
| Controller try/catch pattern | All 5 controllers |
| Legacy vs refactored subscription staging | `CorrespondentService` vs `SubscriptionStagingService` |
| Legacy vs refactored custom field staging | `CorrespondentService` vs `CustomFieldValueStagingService` |
| AppSettingKeys | API root vs Core.Enums |
| Inline correspondent mapping | `CorrespondentRepository` (every method) |

---

## Dead Code

| Item | Evidence |
|------|----------|
| `ExternalIntegrationNotFoundException` | Never thrown |
| `NexusConnection` config | Never read |
| Root `AppSettingKeys.cs` in Core (API namespace) | Superseded by Enums version |
| `PostCustomFieldValuesMapper` | Not wired in factory |

---

## Unused Services

| Service | Status |
|---------|--------|
| `NexusConnection` | Config unused |
| `IEventGridService` in `InternalCorrespondentService` | Injected, unused |

---

## Circular Dependencies

**None detected.** Dependency graph is acyclic: API → Data → Core, API → Core.

---

## Naming Issues

| Issue | Example |
|-------|---------|
| Typo | `Institutution` in repository/interface names |
| Namespace mismatch | `EvergladesCustomFieldMapper` in `Mappers.CustomFields` namespace, file in `CustomFieldMappers/` |
| Inconsistent casing | `Apikey` (EF) vs `APIKey` (Core) |
| Misleading async suffix | `LogMessageAsync` (sync) |

---

## SOLID Violations

| Principle | Violation |
|-----------|-----------|
| **SRP** | `ActiveCampaignService` handles contacts, lists, and fields |
| **OCP** | Adding new institution requires modifying factory switch + new view + mapper |
| **LSP** | N/A — minimal inheritance |
| **ISP** | `IActiveCampaignService` is large (10+ methods) |
| **DIP** | API depends on Data concrete implementations |

---

## DRY Violations

- Controller boilerplate (5 controllers × ~same catch block)
- Dual pipeline implementations (legacy + refactored)
- Dual logging systems
- Dual AppSettingKeys classes

---

## Large Interfaces

| Interface | Methods |
|-----------|---------|
| `IActiveCampaignService` | 10 |
| `IExternalIntegrationRepository` | 4 |
| `ICorrespondentService` | 5 |

---

## Overengineering

- Event-per-custom-field staging (N Event Grid calls for N fields) adds complexity vs bulk endpoint
- Three Event Grid topics for legacy pipeline vs one for refactored

---

## Underengineering

- No authentication
- No retry/resilience policies
- No outbox for event publishing
- No health checks
- No correlation IDs
- No API versioning

---

## Testing Documentation

See [Testing.md](./Testing.md)
