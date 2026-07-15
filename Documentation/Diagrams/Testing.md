# Testing Documentation

## Test Framework

| Component | Technology |
|-----------|------------|
| Framework | xUnit 2.9.3 |
| Mocking | Moq 4.20.72 |
| Assertions | xUnit Assert + FluentAssertions 8.10.0 |
| Coverage | coverlet.collector 10.0.1 |
| SDK | Microsoft.NET.Test.Sdk 18.7.0 |

## Test Structure

```
EDDY.IS.EmailMarketingIntegrator.Test/
├── TestHelper.cs
├── Services/          (14 test classes)
├── Mappers/           (5 test classes)
└── Factories/         (1 test class)
```

## Unit Tests

### Services Tested (14/17 services)

| Service | Test File | Coverage Level |
|---------|-----------|----------------|
| ActiveCampaignService | ActiveCampaignServiceTests | Partial (CreateContact, AddContactToList, GetCustomFieldValues, SetCustomFieldValue) |
| ActiveCampaignExternalIntegrationService | ActiveCampaignExternalIntegrationServiceTests | Good |
| CorrespondentService | CorrespondentServiceTests | Good (all 5 methods) |
| CustomFieldValueCreationService | CustomFieldValueCreationServiceTests | Partial (SetCustomFieldValue only) |
| CustomFieldValueStagingService | CustomFieldValueStagingServiceTests | Good |
| EventGridService | EventGridServiceTests | Basic |
| ExternalCorrespondentCreationService | ExternalCorrespondentCreationServiceTests | Basic |
| ExternalIntegrationListService | ExternalIntegrationListServiceTests | Good |
| InternalCorrespondentCreationService | InternalCorrespondentCreationServiceTests | Basic |
| InternalCorrespondentRetrievalService | InternalCorrespondentRetrievalServiceTests | Basic |
| LeadService | LeadServiceTests | Good |
| LoggingService | LoggingServiceTests | Good |
| SubscriptionService | SubscriptionServiceTests | Partial (SubscribeToList only) |
| SubscriptionStagingService | SubscriptionStagingServiceTests | Basic |

### Services NOT Tested

| Service | Risk |
|---------|------|
| `ConfigurationService` | Low |
| `ExternalCorrespondentService` | **High** — EMS orchestration |
| `InternalCorrespondentService` | Medium |

### Mappers Tested

| Mapper | Tests |
|--------|-------|
| LeadMapper | 9 tests |
| ExternalIntegrationListMapper | 2 tests |
| ActiveCampaignExternalIntegrationMapper | 6 tests |
| EvergladesCustomFieldMapper (data) | 14 tests |
| EvergladesCustomFieldValuesMapper (core) | 3 tests |

### Mappers NOT Tested

- CHCPCustomFieldMapper, PostCustomFieldMapper (data layer)
- CHCPCustomFieldValuesMapper, DynamicCustomFieldValuesMapper, PostCustomFieldValuesMapper (core layer)
- BaseCustomFieldValuesMapper

## Integration Tests

**None.** No `WebApplicationFactory`, Testcontainers, or in-memory database tests.

## Coverage

Coverlet collector is configured but no coverage thresholds or reports found in CI pipeline template (external template — **confidence: low** on CI enforcement).

Estimated coverage based on test inventory:
- Core services: ~60-70% of service classes, ~40% of service methods
- Data repositories: 0%
- API controllers: 0%
- Overall: ~30-40% estimated

## Mocking Strategy

| Pattern | Usage |
|---------|-------|
| Moq `Mock<T>` | All service dependencies |
| `Setup/Returns` | Canned repository and HTTP responses |
| `Verify` | Log calls, method invocations |
| `TestHelper.Compare` | JSON deep equality for complex objects |
| `null` dependencies | Unused constructor params passed as null |
| `It.IsAny<T>()` | Weak verification in Event Grid tests |

## Missing Tests (Priority Order)

1. `ExternalCorrespondentService` — CreateEMS, UpdateEMS, Upsert
2. `SubscriptionService.UnsubscribeByEMSLeadId`
3. `CustomFieldValueCreationService.SetMultipleCustomFieldValues`
4. `ActiveCampaignService` — UpdateContact, EMS methods, RemoveContactFromList, IsDuplicateEmail
5. All 8 repository implementations
6. API controller integration tests
7. `CustomFieldValuesMapperFactory` — CHCP and Dynamic branches
8. End-to-end pipeline test with mocked HTTP

## Recommendations

1. Add `WebApplicationFactory` integration tests for at least one full pipeline path
2. Add repository tests with in-memory EF or test database
3. Fix factory test that may be out of sync with production (InstitutionId=0)
4. Strengthen Event Grid mock verification with exact payload matching
5. Add coverage gate in CI (minimum 70% on Core project)
6. Add tests for `ExternalCorrespondentService` before any EMS workflow changes
