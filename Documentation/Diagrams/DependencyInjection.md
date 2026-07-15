# Dependency Injection Reference

## Registration (Startup.ConfigureDependencies)

All registrations in `Startup.cs` unless noted.

## Lifetime Summary

```mermaid
graph LR
    subgraph Scoped
        S1[17 Services]
        S2[8 Repositories]
        S3[NetCoreLogger]
        S4[CustomFieldValuesMapperFactory]
    end

    subgraph Transient
        T1[EMSContext]
    end

    subgraph Singleton
        NONE[None registered]
    end
```

| Lifetime | Count | Components |
|----------|-------|------------|
| **Scoped** | 27 | All services, all repositories, NetCoreLogger, mapper factory |
| **Transient** | 1 | EMSContext |
| **Singleton** | 0 | — |

## Services (Scoped)

| Interface | Implementation |
|-----------|---------------|
| `ICorrespondentService` | `CorrespondentService` |
| `IInternalCorrespondentRetrievalService` | `InternalCorrespondentRetrievalService` |
| `IExternalCorrespondentCreationService` | `ExternalCorrespondentCreationService` |
| `IInternalCorrespondentCreationService` | `InternalCorrespondentCreationService` |
| `ISubscriptionStagingService` | `SubscriptionStagingService` |
| `ISubscriptionService` | `SubscriptionService` |
| `ICustomFieldValueStagingService` | `CustomFieldValueStagingService` |
| `ICustomFieldValueCreationService` | `CustomFieldValueCreationService` |
| `ILeadService` | `LeadService` |
| `IExternalIntegrationService` | `ActiveCampaignExternalIntegrationService` |
| `IActiveCampaignService` | `ActiveCampaignService` |
| `IConfigurationService` | `ConfigurationService` |
| `ILoggingService` | `LoggingService` |
| `IExternalIntegrationListService` | `ExternalIntegrationListService` |
| `IEventGridService` | `EventGridService` |
| `IExternalCorrespondentService` | `ExternalCorrespondentService` |
| `IInternalCorrespondentService` | `InternalCorrespondentService` |

## Repositories (Scoped)

| Interface | Implementation |
|-----------|---------------|
| `ICorrespondentRepository` | `CorrespondentRepository` |
| `ILeadRepository` | `LeadRepository` |
| `IExternalIntegrationRepository` | `ActiveCampaignExternalIntegrationRepository` |
| `IExternalWebServiceRepository` | `ExternalWebServiceRepository` |
| `ILoggingRepository` | `LoggingRepository` |
| `IExternalIntegrationListRepository` | `ExternalIntegrationListRepository` |
| `IActiveCampaignInstitututionCustomFieldsRepository` | `ActiveCampaignInstitututionCustomFieldsRepository` |
| `IGenericRepository` | `GenericRepository` |

## Factories (Scoped)

| Interface | Implementation |
|-----------|---------------|
| `ICustomFieldValuesMapperFactory` | `CustomFieldValuesMapperFactory` |

## Infrastructure

| Type | Registration | Lifetime |
|------|-------------|----------|
| `EMSContext` | `AddDbContext<EMSContext>(..., ServiceLifetime.Transient)` | Transient |
| `NetCoreLogger` | Factory: `new NetCoreLogger(connStr, "EmailIntegrator")` | Scoped |
| `IHttpClientFactory` | `AddHttpClient()` | Framework-managed |

## Hosted / Background Services

**None registered.**

## Factories Pattern

`CustomFieldValuesMapperFactory` is registered in DI but internally uses `new` to instantiate mappers (not DI-resolved mappers).

## DI Graph (Simplified)

```mermaid
graph TD
    Startup[Startup.ConfigureDependencies]

    Startup --> Services
    Startup --> Repositories
    Startup --> Factory[CustomFieldValuesMapperFactory]
    Startup --> Logger[NetCoreLogger]
    Startup --> DbContext[EMSContext Transient]

    Services --> ActiveCampaignService
    Services --> EventGridService
    Services --> WorkflowServices[Workflow Services x15]

    ActiveCampaignService --> ExternalWebServiceRepository
    ActiveCampaignService --> MapperFactory
    ActiveCampaignService --> CustomFieldsRepo

    EventGridService --> ExternalWebServiceRepository

    Repositories --> DbContext
```

## Issues

1. **Transient DbContext** with Scoped repositories — each repository gets its own context instance within a request if injected separately
2. **No interface for NetCoreLogger** — controllers depend on concrete type
3. **Factory creates mappers with `new`** — mappers not testable via DI substitution
