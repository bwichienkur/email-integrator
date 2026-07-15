# Project: EDDY.IS.EmailMarketingIntegrator.Core

## Purpose

Business logic layer containing domain services, entities, DTOs, interfaces, mappers, factories, enums, and exceptions. No infrastructure dependencies beyond configuration abstractions and Newtonsoft.Json.

## Responsibilities

- Orchestrate lead → ActiveCampaign synchronization workflows
- Publish Azure Event Grid events for pipeline continuation
- Map institution-specific custom fields to ActiveCampaign field IDs
- Define contracts (interfaces) implemented by Data layer
- Encapsulate ActiveCampaign API interaction logic

## Dependencies

### NuGet Packages
| Package | Version | Purpose |
|---------|---------|---------|
| `Microsoft.Extensions.Configuration` | 10.0.9 | `IConfiguration` access |
| `Newtonsoft.Json` | 13.0.4 | JSON serialization |
| `System.Data.SqlClient` | 4.9.1 | *(referenced but SP execution is in Data layer)* |

### Project References
None (leaf library).

## Important Classes

See [Services/ServicesIndex.md](../Services/ServicesIndex.md) for full service catalog.

### Services (17)
| Service | Interface |
|---------|-----------|
| `ActiveCampaignService` | `IActiveCampaignService` |
| `ActiveCampaignExternalIntegrationService` | `IExternalIntegrationService` |
| `ConfigurationService` | `IConfigurationService` |
| `CorrespondentService` | `ICorrespondentService` |
| `CustomFieldValueCreationService` | `ICustomFieldValueCreationService` |
| `CustomFieldValueStagingService` | `ICustomFieldValueStagingService` |
| `EventGridService` | `IEventGridService` |
| `ExternalCorrespondentCreationService` | `IExternalCorrespondentCreationService` |
| `ExternalCorrespondentService` | `IExternalCorrespondentService` |
| `ExternalIntegrationListService` | `IExternalIntegrationListService` |
| `InternalCorrespondentCreationService` | `IInternalCorrespondentCreationService` |
| `InternalCorrespondentRetrievalService` | `IInternalCorrespondentRetrievalService` |
| `InternalCorrespondentService` | `IInternalCorrespondentService` |
| `LeadService` | `ILeadService` |
| `LoggingService` | `ILoggingService` |
| `SubscriptionService` | `ISubscriptionService` |
| `SubscriptionStagingService` | `ISubscriptionStagingService` |

## Folder Documentation

### `Services/`
- **Pattern:** Application services with constructor DI
- **Thread safety:** Not thread-safe; relies on scoped DI per request
- **Issue:** Sync-over-async via `.Result` on HTTP repository calls

### `Interfaces/Services/`, `Interfaces/Repositories/`, `Interfaces/Mappers/`, `Interfaces/Factories/`, `Interfaces/Entities/`
- **Pattern:** Interface segregation — one interface per service/repository
- Repository interfaces live in Core (dependency inversion toward Core)

### `Entities/`
- POCO domain models and ActiveCampaign API models
- `Entities/CustomFields/` — institution-specific field bags implementing `IActiveCampaignInstitutionCustomFields`

### `DTO/`
- `DTO/Requests/` — ActiveCampaign API request wrappers
- `DTO/Responses/` — ActiveCampaign API response models
- `DTO/AzureEvents/` — Event Grid event envelopes and data payloads

### `Mappers/`
- **Pattern:** Template method via `BaseCustomFieldValuesMapper`
- Maps institution field objects + AC field definitions → `ActiveCampaignCustomFieldValue[]`

### `Factories/`
- `CustomFieldValuesMapperFactory` — selects mapper by `InstitutionId`

### `Enums/`
- `Institutions`, `ActionType`, `AppSettingKeys`, `EventGridEventTypes`, `EventGridTopics`, `LogCategory`

### `Exceptions/`
- Domain-specific exceptions; most caught at controller level

## Configuration

Read via `ConfigurationService` from `IConfiguration`:
- `ActiveCampaignBaseAPIUrl`
- `EMSEventGridDomainUrl`, auth key/token
- `VerboseLogging`

## External Services

- ActiveCampaign REST API (via `IExternalWebServiceRepository`)
- Azure Event Grid (via `IExternalWebServiceRepository`)

## Potential Improvements

1. Convert all services to async/await
2. Split `ActiveCampaignService` into focused clients (contacts, lists, fields)
3. Wire `PostCustomFieldValuesMapper` in factory for institution 140
4. Remove duplicate root `AppSettingKeys.cs` (wrong namespace)
5. Add domain validation to entities
6. Consolidate legacy `CorrespondentService` with refactored pipeline
