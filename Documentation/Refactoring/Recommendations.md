# Refactoring Recommendations

Ranked by impact. Each item includes problem, risk, effort, business impact, technical impact, suggested implementation, and priority.

---

## R1: Add Authentication and Webhook Validation

| Attribute | Value |
|-----------|-------|
| **Problem** | All 17 endpoints are anonymous; any network caller can trigger lead sync |
| **Risk** | Low if implemented correctly; medium migration effort for Event Grid config |
| **Effort** | Small–Medium (2-5 days) |
| **Business Impact** | Prevents unauthorized lead manipulation and AC account abuse |
| **Technical Impact** | Establishes security baseline for production |
| **Implementation** | Add Event Grid signature validation middleware; optional API key for non-EG callers; configure App Service IP restrictions |
| **Priority** | **P0 — Critical** |

---

## R2: Remove Secrets from Source Control

| Attribute | Value |
|-----------|-------|
| **Problem** | Event Grid SAS token and SQL connection strings in `appsettings.json` |
| **Risk** | Low — configuration-only change |
| **Effort** | Small (1 day) |
| **Business Impact** | Prevents credential exposure if repo is compromised |
| **Technical Impact** | Requires Azure Key Vault or App Service configuration setup |
| **Implementation** | Move secrets to User Secrets (dev) and Azure App Configuration (prod); rotate exposed tokens; add `.gitignore` pattern if needed |
| **Priority** | **P0 — Critical** |

---

## R3: Convert to Async/Await

| Attribute | Value |
|-----------|-------|
| **Problem** | `.Result` blocking calls in `ActiveCampaignService` and `EventGridService` cause thread pool starvation under load |
| **Risk** | Medium — touches all services, controllers, and repository interfaces |
| **Effort** | Medium–Large (5-10 days) |
| **Business Impact** | Improved reliability under peak lead delivery volumes |
| **Technical Impact** | Better scalability; enables proper cancellation token support |
| **Implementation** | Change `IExternalWebServiceRepository` to async; propagate async through services to controllers; update all tests |
| **Priority** | **P1 — High** |

---

## R4: Deprecate Legacy CorrespondentService Pipeline

| Attribute | Value |
|-----------|-------|
| **Problem** | Two parallel pipelines (legacy `CorrespondentsController` + refactored split) create confusion and double maintenance |
| **Risk** | High if legacy still has active Event Grid subscriptions |
| **Effort** | Medium (3-5 days investigation + migration) |
| **Business Impact** | Reduces operational confusion; simplifies onboarding |
| **Technical Impact** | Removes ~300 lines and 3 Event Grid topics |
| **Implementation** | Audit Event Grid subscriptions; migrate to refactored endpoints; mark legacy controller `[Obsolete]`; remove after validation period |
| **Priority** | **P1 — High** |

---

## R5: Implement Outbox Pattern for Event Publishing

| Attribute | Value |
|-----------|-------|
| **Problem** | DB writes can succeed while Event Grid publish fails, leaving inconsistent state |
| **Risk** | Medium — new table and background processor needed |
| **Effort** | Medium (5-7 days) |
| **Business Impact** | Prevents orphaned AC contacts without list subscriptions or custom fields |
| **Technical Impact** | Reliable event delivery; enables replay |
| **Implementation** | Add `email.EventOutbox` table; write events in same transaction as correspondent insert; add hosted service or Azure Function to publish outbox entries |
| **Priority** | **P1 — High** |

---

## R6: Change DbContext to Scoped Lifetime

| Attribute | Value |
|-----------|-------|
| **Problem** | Transient DbContext may open multiple SQL connections per request |
| **Risk** | Low |
| **Effort** | Small (hours) |
| **Business Impact** | Minimal direct impact |
| **Technical Impact** | Standard EF pattern; reduced connection overhead |
| **Implementation** | Change `ServiceLifetime.Transient` to `Scoped` in `Startup.cs:33` |
| **Priority** | **P2 — Medium** |

---

## R7: Split ActiveCampaignService

| Attribute | Value |
|-----------|-------|
| **Problem** | 540-line god class handles contacts, lists, and fields |
| **Risk** | Low — interface segregation |
| **Effort** | Medium (3-5 days) |
| **Business Impact** | None direct |
| **Technical Impact** | Improved testability and maintainability |
| **Implementation** | Extract `IActiveCampaignContactService`, `IActiveCampaignListService`, `IActiveCampaignFieldService`; keep facade if needed for backward compat |
| **Priority** | **P2 — Medium** |

---

## R8: Wire PostCustomFieldValuesMapper for Institution 140

| Attribute | Value |
|-----------|-------|
| **Problem** | Post University has dedicated view and mapper but factory routes to Dynamic mapper |
| **Risk** | Medium — may change field mapping behavior for Post U |
| **Effort** | Small (1 day) |
| **Business Impact** | Correct custom field sync for Post University leads |
| **Technical Impact** | Adds factory branch; needs regression test |
| **Implementation** | Add `else if (InstitutionId == PostUniversity)` branch in `CustomFieldValuesMapperFactory` |
| **Priority** | **P2 — Medium** |

---

## R9: Externalize Hardcoded Business Rules

| Attribute | Value |
|-----------|-------|
| **Problem** | List ID 11 and Institution 149 hardcoded for CMU duplicate handling |
| **Risk** | Low |
| **Effort** | Small (1-2 days) |
| **Business Impact** | Easier to configure new institutions with duplicate handling |
| **Technical Impact** | Move to DB config or appsettings |
| **Implementation** | Add `DuplicateResubscribeListId` column to `ExternalIntegration` or institution config table |
| **Priority** | **P2 — Medium** |

---

## R10: Consolidate Logging

| Attribute | Value |
|-----------|-------|
| **Problem** | Two logging systems (ILoggingService + NetCoreLogger) with different destinations |
| **Risk** | Low |
| **Effort** | Medium (3-5 days) |
| **Business Impact** | Unified operational visibility |
| **Technical Impact** | Single logging pipeline; easier correlation |
| **Implementation** | Extend ILoggingService to handle exceptions; remove direct NetCoreLogger from controllers; or adopt Serilog + Application Insights |
| **Priority** | **P3 — Low** |

---

## R11: Add Integration Tests

| Attribute | Value |
|-----------|-------|
| **Problem** | Zero integration tests; repositories and controllers untested |
| **Risk** | Low |
| **Effort** | Medium (5-7 days) |
| **Business Impact** | Catches regressions before deployment |
| **Technical Impact** | Confidence for refactoring |
| **Implementation** | WebApplicationFactory + Testcontainers SQL Server + mocked HTTP handler |
| **Priority** | **P2 — Medium** |

---

## R12: Cache Integration Configuration

| Attribute | Value |
|-----------|-------|
| **Problem** | Integration config and lists queried on every request |
| **Risk** | Low — stale cache if config changes |
| **Effort** | Small (1-2 days) |
| **Business Impact** | Faster lead processing |
| **Technical Impact** | Reduced DB load |
| **Implementation** | `IMemoryCache` with 5-15 minute TTL for integration + list lookups |
| **Priority** | **P3 — Low** |

---

## Impact Matrix

```mermaid
quadrantChart
    title Refactoring Priority Matrix
    x-axis Low Effort --> High Effort
    y-axis Low Impact --> High Impact
    quadrant-1 Plan Carefully
    quadrant-2 Do First
    quadrant-3 Deprioritize
    quadrant-4 Quick Wins

    R2 Secrets: [0.15, 0.95]
    R1 Auth: [0.35, 0.98]
    R6 DbContext: [0.05, 0.35]
    R8 Post Mapper: [0.10, 0.55]
    R3 Async: [0.65, 0.85]
    R4 Legacy: [0.50, 0.75]
    R5 Outbox: [0.60, 0.80]
    R7 Split AC: [0.45, 0.50]
    R11 Tests: [0.55, 0.65]
    R10 Logging: [0.40, 0.30]
    R12 Cache: [0.20, 0.25]
```

---

## Modernization Roadmap (Suggested)

| Phase | Items | Goal |
|-------|-------|------|
| **Phase 1 — Secure** | R1, R2 | Production-safe deployment |
| **Phase 2 — Stabilize** | R3, R5, R6, R11 | Reliable under load |
| **Phase 3 — Simplify** | R4, R7, R9, R10 | Reduce complexity |
| **Phase 4 — Extend** | R8, R12, new institutions | Business feature growth |
