# Project: EDDY.IS.EmailMarketingIntegrator.Test

## Purpose

Unit test project validating mappers, factory, and core service business logic.

## Responsibilities

- Test guard clauses, happy paths, and error paths for services
- Test entity/view-to-domain mapper correctness
- Test HTTP error handling matrix for ActiveCampaign integration

## Dependencies

### Project References
- `EDDY.IS.EmailMarketingIntegrator.Core`
- `EDDY.IS.EmailMarketingIntegrator.Data`

### NuGet Packages
| Package | Version |
|---------|---------|
| `xunit` | 2.9.3 |
| `Moq` | 4.20.72 |
| `FluentAssertions` | 8.10.0 |
| `Microsoft.NET.Test.Sdk` | 18.7.0 |
| `coverlet.collector` | 10.0.1 |

## Test Inventory

| Folder | Files | Approx Tests |
|--------|-------|--------------|
| `Services/` | 14 | ~120 |
| `Mappers/` | 5 | ~25 |
| `Factories/` | 1 | 2 |
| Root | `TestHelper.cs` | Utility |

## Mocking Strategy

- **Moq** for all service dependencies
- **TestHelper.Compare** — JSON serialization for deep equality in mock verification
- **TestHelper.GetTestLead** — standard test lead fixture
- Some tests pass `null` for unused constructor dependencies

## Coverage Areas

| Covered | Not Covered |
|---------|-------------|
| ActiveCampaignService (partial) | UpdateContact, EMS methods, RemoveContactFromList, SetMultipleCustomFieldValues |
| CorrespondentService (full pipeline) | ExternalCorrespondentService |
| Event-driven staging services | All repositories |
| Lead/ExternalIntegration mappers | CHCP/Post data mappers |
| Factory (partial — Everglades only) | CHCP, Dynamic factory branches |

## Missing Tests (Priority)

1. `ExternalCorrespondentService` — EMS orchestration
2. `SubscriptionService.UnsubscribeByEMSLeadId`
3. `CustomFieldValueCreationService.SetMultipleCustomFieldValues`
4. All repository implementations
5. Integration/end-to-end tests with TestServer
6. Factory test for InstitutionId=0 may be **out of sync** with production (expects null, production returns Dynamic mapper)

## Potential Improvements

1. Add integration tests with in-memory EF or Testcontainers
2. Fix factory test vs production mismatch
3. Add tests for untested ActiveCampaignService methods
4. Strengthen Event Grid mock verification (replace `It.IsAny`)
5. Add API controller tests with `WebApplicationFactory`
