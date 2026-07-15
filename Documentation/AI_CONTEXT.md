# AI Knowledge Base — Email Marketing Integrator

> **Purpose:** Enable another AI agent or engineer to immediately understand this application for maintenance, extension, or modernization.

---

## One-Line Summary

Event-driven ASP.NET Core API that syncs EMS leads to ActiveCampaign via Azure Event Grid webhooks, SQL Server, and REST APIs.

---

## Solution Layout

```
EmailMarketingIntegrator/
├── EDDY.IS.EmailMarketingIntegrator/          # API (Controllers, Startup, Middleware)
├── EDDY.IS.EmailMarketingIntegrator.Core/     # Services, Entities, DTOs, Interfaces
├── EDDY.IS.EmailMarketingIntegrator.Data/     # EF Context, Repositories, Mappers
└── EDDY.IS.EmailMarketingIntegrator.Test/   # xUnit tests
```

**Dependency direction:** API → Core ← Data. API also references Data directly for DI registration.

---

## Architecture

- **Style:** Layered + Event-Driven Choreography
- **No auth** at application layer — Event Grid + network security assumed
- **No background jobs** — all work is HTTP-triggered
- **No EF migrations** — database schema managed externally; EF scaffold from existing DB

---

## Key Workflows (Happy Path — Refactored Pipeline)

```
LeadDeliveredEvent
  → ExternalCorrespondents/Create          (AC contact)
  → InternalCorrespondents/Create          (DB correspondent)
  → Subscriptions/StageListSubscriptions   (N events)
  → Subscriptions/SubscribeToList          (AC list add)
  → CustomFieldValues/StageCustomFieldValues
  → CustomFieldValues/SetCustomFieldValue  (per field)
```

EMS variant uses `CreateEMS`/`UpdateEMS` and `SetMultipleCustomFieldValues`.

Legacy pipeline: all steps on `CorrespondentsController` with different Event Grid topics.

---

## Business Rules (Critical)

1. **Institution → ActiveCampaign account** mapping via `email.ExternalIntegration` + `email.ActiveCampaignIntegrationDetail`
2. **Institution 149 (CMU):** duplicate email on create → resubscribe existing contact to **hardcoded list 11**
3. **Custom fields:** institution 138/139 have dedicated SQL views + mappers; all others use stored procedures (`CreateSPName`/`UpdateSPName`) + `DynamicCustomFieldValuesMapper`
4. **Post University (140):** has `PostCustomFieldValuesMapper` but factory routes it to **Dynamic** mapper — likely oversight
5. **Only first event** in webhook array is processed
6. **`SendEmptyValues`** on integration controls whether empty strings are sent to AC

---

## Naming Conventions

| Pattern | Example |
|---------|---------|
| Services | `{Domain}Service` implementing `I{Domain}Service` |
| Repositories | `{Entity}Repository` implementing `I{Entity}Repository` |
| Events | `{Action}Event` with nested `{Action}EventData` |
| Event types | String constants in `EventGridEventTypes` |
| Topics | String constants in `EventGridTopics` |
| Config keys | String constants in `Core.Enums.AppSettingKeys` |
| Typo preserved | `Institutution` in custom fields repository name |

---

## Coding Standards (Observed)

- **Sync-over-async:** Core services use `.Result` on repository HTTP calls — do not assume async/await throughout
- **JSON:** Newtonsoft.Json for serialization; camelCase for AC API via `CamelCasePropertyNamesContractResolver`
- **Logging:** Two systems — `ILoggingService` → `email.ExternalIntegrationLog` table AND `NetCoreLogger` → EddyLogging DB (controllers use latter for exceptions)
- **Validation:** Guard clauses with `ArgumentNullException`, `ArgumentException`; domain exceptions for not-found
- **DI lifetime:** All services/repositories Scoped; `EMSContext` Transient
- **No Options pattern** — direct `IConfiguration` access

---

## Important Classes (Quick Reference)

| Class | Role |
|-------|------|
| `ActiveCampaignService` | All ActiveCampaign REST API calls |
| `EventGridService` | Publish events to Azure Event Grid |
| `ExternalCorrespondentCreationService` | IS lead → AC contact |
| `ExternalCorrespondentService` | EMS create/update/upsert |
| `InternalCorrespondentCreationService` | Persist correspondent mapping |
| `SubscriptionStagingService` / `SubscriptionService` | List subscription flow |
| `CustomFieldValueStagingService` / `CustomFieldValueCreationService` | Custom field flow |
| `CorrespondentService` | Legacy all-in-one pipeline |
| `CustomFieldValuesMapperFactory` | Institution → mapper selection |
| `EMSContext` | EF Core DbContext |
| `GenericRepository` | Dynamic stored procedure execution |

---

## Database Relationships (EMS Database)

```
email.ExternalIntegration (1) ──< email.Correspondent >── Lead (1)
         │
         ├── (1:1) email.ActiveCampaignIntegrationDetail
         └── (1:N) email.ExternalIntegrationList

Views (read-only, keyless):
  email.VW_ExternalIntegrationLead
  email.VW_EvergladesActiveCampaignCustomFieldValues
  email.VW_CHCPActiveCampaignCustomFieldValues
  email.VW_PostActiveCampaignCustomFieldValues

Log: email.ExternalIntegrationLog
```

**Schema:** Most integration tables in `email` schema; `Lead` table appears in default schema (`dbo`).

---

## External Systems

| System | Config Key / Connection | Auth |
|--------|------------------------|------|
| ActiveCampaign API v3 | `ActiveCampaignBaseAPIUrl` | `Api-Token` header per integration |
| Azure Event Grid | `EMSEventGridDomainUrl`, `EMSEventGridDomainAuthKey`, `EMSEventGridDomainAuthToken` | Custom auth header |
| EMS SQL Server | `ConnectionStrings:EMSConnection` | Windows/Trusted Connection |
| EddyLogging SQL | `ConnectionStrings:EddyLoggingConnection` | Windows/Trusted Connection |

---

## API Endpoints (All POST)

| Route | Action |
|-------|--------|
| `/api/ExternalCorrespondents/Create` | IS lead → AC contact |
| `/api/ExternalCorrespondents/Upsert` | IS lead upsert |
| `/api/ExternalCorrespondents/CreateEMS` | EMS lead create |
| `/api/ExternalCorrespondents/UpdateEMS` | EMS lead update |
| `/api/InternalCorrespondents/Create` | Persist correspondent |
| `/api/InternalCorrespondents/CreateEMS` | EMS persist correspondent |
| `/api/Subscriptions/StageListSubscriptions` | Stage list events |
| `/api/Subscriptions/SubscribeToList` | AC list subscribe |
| `/api/Subscriptions/UnsubscribeByEMSLeadId` | AC list unsubscribe |
| `/api/CustomFieldValues/StageCustomFieldValues` | Stage field events |
| `/api/CustomFieldValues/SetCustomFieldValue` | AC set one field |
| `/api/CustomFieldValues/SetMultipleCustomFieldValues` | AC bulk fields |
| `/api/Correspondents/*` | Legacy pipeline (5 endpoints) |

---

## Institutions Enum

```csharp
EvergladesUniversity = 138
CHCP = 139
PostUniversity = 140
CentralMichiganUniversity = 149
```

---

## Patterns Used

Repository, Factory, Strategy (institution mappers), DTO/Anti-corruption layer, Middleware (Event Grid handshake)

---

## Known Technical Debt (Top Priority)

1. No application authentication
2. Sync-over-async (`.Result`)
3. Secrets in appsettings.json
4. Hardcoded list ID 11 and institution 149
5. Duplicate legacy + refactored pipelines
6. Transient DbContext lifetime
7. PostCustomFieldValuesMapper not wired in factory

---

## Testing

- Framework: xUnit + Moq + FluentAssertions
- ~150+ tests covering services and mappers
- **Gaps:** No repository tests, no integration tests, `ExternalCorrespondentService` untested, several AC service methods untested

---

## Deployment

- Azure App Service: `waeddyextemailmarketingdev`
- CI: `ci-pipelines.yaml` on feature branches
- Publish profile: `NonProd.pubxml`

---

## Files to Read First

1. `Startup.cs` — DI and pipeline
2. `ExternalCorrespondentCreationService.cs` — primary entry workflow
3. `ActiveCampaignService.cs` — external API integration
4. `EMSContext.cs` — database model
5. `EventGridEventTypes.cs` + `EventGridTopics.cs` — event contract
6. `CustomFieldValuesMapperFactory.cs` — institution branching

---

## Documentation Index

| Document | Path |
|----------|------|
| Executive Summary | `Documentation/ExecutiveSummary.md` |
| Architecture | `Documentation/Architecture.md` |
| Business Processes | `Documentation/BusinessProcesses.md` |
| API Reference | `Documentation/APIs/` |
| Database | `Documentation/Database/` |
| Projects | `Documentation/Projects/` |
| Security | `Documentation/Security/` |
| Refactoring | `Documentation/Refactoring/` |
| Diagrams | `Documentation/Diagrams/` |
