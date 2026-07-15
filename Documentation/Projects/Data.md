# Project: EDDY.IS.EmailMarketingIntegrator.Data

## Purpose

Data access layer providing EF Core DbContext, repository implementations, entity-to-domain mappers, and HTTP client wrapper for external APIs.

## Responsibilities

- EF Core mapping to EMS SQL Server database (`email` schema)
- CRUD operations on correspondents, leads, integration config, logs
- Institution-specific custom field retrieval from SQL views
- Dynamic stored procedure execution for generic custom fields
- HTTP calls to ActiveCampaign and Event Grid

## Dependencies

### Project References
- `EDDY.IS.EmailMarketingIntegrator.Core`

### NuGet Packages
| Package | Version | Purpose |
|---------|---------|---------|
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.9 | EF Core SQL Server |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.9 | Scaffold tooling |
| `Microsoft.Extensions.Http` | 10.0.9 | `IHttpClientFactory` |

## Important Classes

### DbContext
| Class | Purpose |
|-------|---------|
| `EMSContext` | Primary EF Core context — 6 tables + 4 views |
| `ConnectionStringCheckInPrevention` | Partial class preventing hardcoded connection strings |

### Repositories
| Class | Interface | Data Access |
|-------|-----------|-------------|
| `CorrespondentRepository` | `ICorrespondentRepository` | EF LINQ |
| `LeadRepository` | `ILeadRepository` | EF LINQ |
| `ActiveCampaignExternalIntegrationRepository` | `IExternalIntegrationRepository` | EF LINQ + joins |
| `ExternalIntegrationListRepository` | `IExternalIntegrationListRepository` | EF LINQ |
| `ActiveCampaignInstitututionCustomFieldsRepository` | `IActiveCampaignInstitututionCustomFieldsRepository` | EF views |
| `LoggingRepository` | `ILoggingRepository` | EF insert |
| `GenericRepository` | `IGenericRepository` | EF view + ADO.NET SP |
| `ExternalWebServiceRepository` | `IExternalWebServiceRepository` | HttpClient |

### Mappers
| Class | Maps |
|-------|------|
| `LeadMapper` | Context.Lead → Core.Entities.Lead |
| `ActiveCampaignExternalIntegrationMapper` | Integration + Detail → ActiveCampaignExternalIntegration |
| `ExternalIntegrationListMapper` | Context lists → Core lists |
| `EvergladesCustomFieldMapper` | View → EvergladesCustomFields |
| `CHCPCustomFieldMapper` | View → CHCPCustomFields |
| `PostCustomFieldMapper` | View → PostCustomFields |

## Configuration

Connection string injected via DI: `ConnectionStrings:EMSConnection`

## External Services

- ActiveCampaign API (HTTP)
- Azure Event Grid (HTTP)

## Folder Documentation

### `Context/`
- **Pattern:** Database-first EF scaffold
- **Entities:** Separate from Core entities (anti-corruption at repository boundary)
- **Keyless entities:** Views and some tables use `HasNoKey()`
- **Schema:** `email` schema for integration tables; `Lead` in default schema

### `Repositories/`
- **Pattern:** One repository per aggregate/interface
- **Lifetime:** Scoped (registered in Startup)
- **Issue:** `LoggingRepository` methods named `*Async` but are synchronous

### `Mappers/`
- **Pattern:** Static or instance classes with `Map()` method
- **No AutoMapper** — all mapping is hand-written

## Potential Improvements

1. Change DbContext to Scoped lifetime
2. Make logging repository truly async
3. Fix namespace mismatch (`EvergladesCustomFieldMapper` in `Mappers.CustomFields` vs folder `CustomFieldMappers`)
4. Fix typo "Institutution" across repository names
5. Move `ExternalWebServiceRepository` to Infrastructure/Core (not data access)
6. Add EF migrations or document scaffold refresh process
7. Consolidate inline mapping in `CorrespondentRepository` into dedicated mapper
