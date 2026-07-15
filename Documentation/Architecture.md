# 2–3. Solution Overview & Architecture

## Solution Projects

| Project | Assembly | Purpose |
|---------|----------|---------|
| **EDDY.IS.EmailMarketingIntegrator.API** | Web host | HTTP endpoints, middleware, DI composition, Swagger |
| **EDDY.IS.EmailMarketingIntegrator.Core** | Class library | Business logic, domain entities, DTOs, service interfaces |
| **EDDY.IS.EmailMarketingIntegrator.Data** | Class library | EF Core DbContext, repositories, HTTP client, mappers |
| **EDDY.IS.EmailMarketingIntegrator.Test** | Test project | Unit tests (xUnit) |

**Evidence:** `EDDY.IS.EmailMarketingIntegrator.sln` lines 6–13.

## Project References (Dependency Graph)

```mermaid
graph TD
    API[EDDY.IS.EmailMarketingIntegrator.API]
    Core[EDDY.IS.EmailMarketingIntegrator.Core]
    Data[EDDY.IS.EmailMarketingIntegrator.Data]
    Test[EDDY.IS.EmailMarketingIntegrator.Test]

    API --> Core
    API --> Data
    Data --> Core
    Test --> Core
    Test --> Data
```

### Reference Details

| Project | References |
|---------|------------|
| API | Core, Data |
| Core | *(none — leaf domain layer)* |
| Data | Core |
| Test | Core, Data |

**Architectural note:** API references Data directly, bypassing strict dependency inversion (API → Data → Core instead of API → Core only). Repositories are registered in `Startup.cs` from the Data assembly.

## Startup Sequence

```mermaid
sequenceDiagram
    participant Host as Program.Main
    participant Startup as Startup
    participant DI as ServiceCollection
    participant Pipe as Middleware Pipeline

    Host->>Startup: ConfigureServices
    Startup->>DI: AddDbContext EMSContext (Transient)
    Startup->>DI: AddControllers, AddHttpClient, AddSwaggerGen
    Startup->>DI: Register 17 services, 8 repositories, 1 factory
    Startup->>DI: Register NetCoreLogger (Scoped)
    Host->>Startup: Configure
    Startup->>Pipe: UseDeveloperExceptionPage (Dev)
    Startup->>Pipe: UseHttpsRedirection
    Startup->>Pipe: UseSwagger / SwaggerUI (root)
    Startup->>Pipe: UseRouting
    Startup->>Pipe: UseAuthorization (no auth configured)
    Startup->>Pipe: UseEventGridHandshake
    Startup->>Pipe: MapControllers
```

**Evidence:**

```14:24:EmailMarketingIntegrator/EDDY.IS.EmailMarketingIntegrator/Program.cs
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
```

## Application Lifecycle

1. **Request ingress** — Event Grid POSTs JSON array of events to `/api/{Controller}/{Action}`
2. **Handshake middleware** — If `ValidationCode` present, respond immediately (subscription validation)
3. **Controller** — Deserializes first event only (`events?.FirstOrDefault()`)
4. **Service layer** — Validates input, loads lead/integration from DB, calls ActiveCampaign or Event Grid
5. **Response** — JSON string `{"Successful": true|false}` with HTTP 200/201/500
6. **Outbound events** — Successful steps publish next Event Grid event for downstream handlers

No background hosted services, Hangfire, or Quartz jobs exist in this solution.

## Architecture Style

### Primary: Layered + Event-Driven Choreography

| Pattern | Implementation |
|---------|----------------|
| **Layered** | API → Services (Core) → Repositories (Data) |
| **Event-driven** | Azure Event Grid events chain multi-step workflows |
| **Repository** | `ICorrespondentRepository`, `ILeadRepository`, etc. |
| **Factory** | `CustomFieldValuesMapperFactory` selects institution mapper |
| **Strategy** | Institution-specific custom field mappers and SQL views |
| **DTO / Anti-corruption** | ActiveCampaign request/response DTOs separate from domain entities |

### Why Built This Way

1. **Event Grid** allows EMS to fire-and-forget lead events without waiting for full ActiveCampaign sync
2. **Layered split** matches team boundaries (API hosting vs business rules vs data access)
3. **Institution branching** reflects real-world variance — each school has different ActiveCampaign custom fields
4. **Database views** (`VW_Everglades*`, `VW_CHCP*`, `VW_Post*`) push institution-specific SQL to DBAs rather than C# queries

**Confidence:** High for structural patterns; medium for original team intent (inferred).

## Architectural Violations

| Violation | Description | Location |
|-----------|-------------|----------|
| **API → Data reference** | Presentation layer depends on persistence implementation | `API.csproj` project reference to Data |
| **Sync-over-async in Core** | Services block on `.Result` for HTTP | `ActiveCampaignService.cs`, `EventGridService.cs` |
| **Anemic domain** | Entities are property bags; all logic in services | `Core/Entities/` |
| **God service** | `ActiveCampaignService` handles all AC API operations (~540 lines) | `ActiveCampaignService.cs` |
| **Duplicate workflows** | Two parallel pipelines (legacy + refactored) | `CorrespondentService` vs split controllers |
| **Configuration in two places** | Duplicate `AppSettingKeys` | API namespace vs Core.Enums |
| **Transient DbContext** | Non-standard EF lifetime; risk of inconsistent reads within request | `Startup.cs:33` |
| **HTTP repository in Data layer** | `ExternalWebServiceRepository` is not data access | `Data/Repositories/` |

## Folder Structure by Project

See [Projects/](./Projects/) for per-project documentation.

### API (`EDDY.IS.EmailMarketingIntegrator/`)

| Folder | Purpose |
|--------|---------|
| `Controllers/` | 5 controllers, 17 POST endpoints |
| `Middleware/` | Event Grid subscription handshake |
| `Properties/` | Launch settings, Azure publish profiles |

### Core (`EDDY.IS.EmailMarketingIntegrator.Core/`)

| Folder | Purpose |
|--------|---------|
| `Services/` | 17 service implementations |
| `Interfaces/` | Service, repository, mapper, factory contracts |
| `Entities/` | Domain and ActiveCampaign models |
| `DTO/` | Requests, responses, Azure event envelopes |
| `Enums/` | Institutions, event types, config keys |
| `Mappers/` | AC custom field value mappers |
| `Factories/` | Mapper factory |
| `Exceptions/` | Domain-specific exceptions |

### Data (`EDDY.IS.EmailMarketingIntegrator.Data/`)

| Folder | Purpose |
|--------|---------|
| `Context/` | EF entities, `EMSContext`, scaffold guard |
| `Repositories/` | 8 repository implementations |
| `Mappers/` | Context entity → Core entity mappers |

### Test (`EDDY.IS.EmailMarketingIntegrator.Test/`)

| Folder | Purpose |
|--------|---------|
| `Services/` | 14 service test classes |
| `Mappers/` | 5 mapper test classes |
| `Factories/` | Factory test class |

## Design Patterns Catalog

See [Diagrams/DesignPatterns.md](./Diagrams/DesignPatterns.md) for full pattern inventory with code references.

## Dependency Injection Summary

See [Diagrams/DependencyInjection.md](./Diagrams/DependencyInjection.md).

All business services and repositories: **Scoped**.  
`EMSContext`: **Transient** (exception).  
`NetCoreLogger`: **Scoped** (factory registration).  
No Singleton or Transient service registrations beyond DbContext.

## Configuration Architecture

No Options pattern (`IOptions<T>`). Configuration read via:

- `IConfiguration.GetConnectionString()` in `Startup.cs`
- `IConfiguration[key]` in `ConfigurationService.cs`

See [Deployment/Configuration.md](./Deployment/Configuration.md).

## Authentication Architecture

**None configured.** `UseAuthorization()` without `AddAuthentication()`. See [Security/Authentication.md](./Security/Authentication.md).
