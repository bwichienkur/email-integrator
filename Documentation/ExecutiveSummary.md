# 1. Executive Summary

## What the Application Does

**EDDY.IS.EmailMarketingIntegrator** is an ASP.NET Core Web API that synchronizes lead and correspondent data between **Education Dynamics' EMS (Enrollment Management System)** and **ActiveCampaign** email marketing accounts. It operates as an **event-driven integration hub**: Azure Event Grid delivers domain events to HTTP webhook endpoints; the API performs database lookups, calls ActiveCampaign REST APIs, persists cross-system identity mappings, and publishes follow-on events to continue multi-step workflows.

**Evidence:** Solution name and Swagger description in `Startup.cs`; event types in `EventGridEventTypes.cs`; ActiveCampaign HTTP calls in `ActiveCampaignService.cs`.

## Business Problem It Solves

Higher-education institutions use ActiveCampaign for nurture campaigns, but lead data originates in EMS (and related IS/Nexus systems). Marketing teams need:

1. **Contact creation** in the correct ActiveCampaign account per institution
2. **List subscription** to institution-specific marketing lists
3. **Custom field population** with institution-specific lead attributes (program, campus, UTM, etc.)
4. **Idempotent / upsert behavior** when leads are updated or re-delivered
5. **Auditability** of integration activity

This service decouples EMS from ActiveCampaign via Event Grid so each step can retry independently and scale horizontally.

**Confidence:** High — inferred from workflow orchestration across `ExternalCorrespondentCreationService`, `SubscriptionStagingService`, `CustomFieldValueStagingService`, and institution-specific custom field views.

## Primary Users

| User / System | Role |
|---------------|------|
| **Azure Event Grid** | Primary caller — delivers webhook events to API endpoints |
| **EMS / Data Exchange pipelines** | Originates lead delivery events (`LeadDelivered`, `EMSLead`, etc.) |
| **Operations / DevOps** | Deploys to Azure App Service or IIS; monitors EddyLogging DB |
| **Marketing / CRM admins** | Indirect beneficiaries — contacts appear in ActiveCampaign with correct fields |
| **Developers** | Extend institution mappings, add integrations, maintain API endpoints |

No human-facing UI exists in this repository.

## Major Workflows

1. **IS Lead Delivered (Create)** — `LeadDeliveredEvent` → create AC contact → `ExternalCorrespondentCreated` → internal correspondent → stage subscriptions & custom fields → subscribe lists → set field values
2. **IS Lead Upsert** — `LeadDeliveredUpsertEvent` → create or update AC contact with duplicate-email handling
3. **EMS Lead Create/Update** — `EMSLeadEvent` → EMS-specific contact CRUD → EMS internal correspondent events
4. **Legacy monolithic pipeline** — `CorrespondentService` chains all steps via separate Event Grid topics (still exposed on `CorrespondentsController`)
5. **Unsubscribe** — `UnsubscribeByEMSLeadIdEvent` → remove contact from all integration lists

See [BusinessProcesses.md](./BusinessProcesses.md) and [Diagrams/Workflows.md](./Diagrams/Workflows.md).

## Major Integrations

| System | Direction | Purpose |
|--------|-----------|---------|
| **SQL Server — EMS database** | Read/Write | Leads, correspondents, integration config, custom field views |
| **SQL Server — EddyLogging** | Write | Exception and operational logging via `EDDY.IS.NetCoreLogging` |
| **ActiveCampaign API v3** | Read/Write | Contacts, list membership, custom fields |
| **Azure Event Grid Domain** | Inbound (via HTTP) + Outbound (publish) | Event choreography |
| **SQL Server — Nexus** | Config only | Connection string present but **unused** in code |

## High-Level Architecture

```
Event Grid → ASP.NET Core API (Controllers)
                ↓
           Core Services (business logic)
                ↓
    ┌───────────┴───────────┐
    ↓                       ↓
Data Repositories      HTTP Repository
(EF Core / ADO.NET)    (ActiveCampaign, Event Grid)
    ↓
SQL Server (EMS)
```

**Style:** Layered architecture with **event-driven choreography** (not orchestration). Repository pattern for data access. Factory pattern for institution-specific custom field mapping.

## Technology Stack

| Layer | Technology |
|-------|------------|
| Runtime | .NET 10.0 (`net10.0`) |
| Web framework | ASP.NET Core (Program + Startup pattern) |
| ORM | Entity Framework Core 10.0.9 (SQL Server) |
| HTTP | `IHttpClientFactory`, synchronous `.Result` in Core services |
| Serialization | Newtonsoft.Json |
| API docs | Swashbuckle (Swagger UI at `/`) |
| Logging | `EDDY.IS.NetCoreLogging` (custom package) |
| Testing | xUnit, Moq, FluentAssertions, coverlet |
| CI | Azure DevOps (`ci-pipelines.yaml`) |

## Deployment Model

- **Primary target:** Azure App Service (`waeddyextemailmarketingdev.azurewebsites.net`) via Web Deploy / Zip Deploy publish profiles
- **Alternate:** FileSystem publish to IIS path (`NonProd.pubxml` → `C:\Deploy\EMS1669\EmailIntegrator`)
- **CI pipeline:** `ci-pipelines.yaml` builds on `feature/*` branches and PRs to `development`, `qa`, `uat`
- **Build agent:** Windows pool "Back Office"

**Confidence:** High — from publish profiles and pipeline YAML.

## Strengths

1. **Clear separation** of API, Core, and Data projects
2. **Event-driven decoupling** allows independent scaling and retry of pipeline stages
3. **Institution extensibility** via SQL views + mapper classes + stored procedure names on `ExternalIntegration`
4. **Comprehensive unit tests** for core services and mappers (~150+ test cases)
5. **Database-first EF scaffolding** with connection-string guard (`ConnectionStringCheckInPrevention.cs`)

## Weaknesses

1. **No application-level authentication** — endpoints are anonymous; security relies on network/Event Grid configuration
2. **Sync-over-async** — `.Result` on HTTP calls blocks thread pool threads
3. **Duplicate pipeline paths** — legacy `CorrespondentService` vs refactored split controllers
4. **Secrets in source** — Event Grid SAS token and connection strings in `appsettings.json`
5. **Transient DbContext** — unusual lifetime; can cause multiple connections per request
6. **No EF migrations** — schema managed externally; no migration history in repo
7. **Incomplete factory wiring** — `PostCustomFieldValuesMapper` exists but Post University (140) uses dynamic mapper instead

## Technical Debt

| Item | Severity | Reference |
|------|----------|-----------|
| Hardcoded list ID `11` for CMU duplicate resubscribe | Medium | `ExternalCorrespondentCreationService.cs:59` |
| Hardcoded institution `149` for duplicate email | Medium | `ActiveCampaignService.cs:68` |
| Duplicate `AppSettingKeys` classes (API vs Core) | Low | `Startup.cs`, `ConfigurationService.cs` |
| Typo "Institutution" in repository names | Low | Multiple files |
| `Async` suffix on sync logging methods | Low | `LoggingRepository.cs` |
| Copy-paste errors in controller exception logging | Low | `CustomFieldValuesController.cs` |
| Unused DI dependencies injected as null in tests | Low | Test project |
| README is placeholder TODO | Low | `README.md` |

---

**Document scope:** Solution `EDDY.IS.EmailMarketingIntegrator.sln` — 4 projects analyzed (API, Core, Data, Test).
