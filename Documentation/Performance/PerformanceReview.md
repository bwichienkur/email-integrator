# Performance Review

## Memory Allocations

| Area | Concern | Severity |
|------|---------|----------|
| JSON serialization | Full request/response serialized for logging on every AC call when verbose | Medium |
| Event Grid events | New `GenericEvent` objects per push; single-element arrays | Low |
| String concatenation | URL building via `string.Format` | Low |
| `ExpandoObject` in SP results | Dynamic dictionary for stored procedure results | Low |

---

## LINQ Inefficiencies

| Location | Issue | Impact |
|----------|-------|--------|
| `ExternalIntegrationListRepository` | `.ToList()` on small filtered sets | Negligible |
| `ActiveCampaignInstitututionCustomFieldsRepository` | Separate queries per institution branch | Low — single row expected |
| CHCP dupe phone check | Additional join query | Low — runs once per CHCP lead |

No significant LINQ anti-patterns (e.g., `.ToList()` before `.Where()` on large datasets) identified.

**Confidence:** Medium — based on code review; no runtime profiling performed.

---

## Large Object Allocations

- Request/response bodies stored as strings in `ExternalIntegrationLog` — could grow large with verbose logging
- Full event arrays serialized in exception handlers

---

## N+1 Queries

**Not detected** in EF usage. Each service method typically performs 1-3 targeted queries.

Custom field staging loops over in-memory collections, not DB round-trips.

---

## Async Correctness

| Issue | Location | Impact |
|-------|----------|--------|
| **Sync-over-async** | `ActiveCampaignService` — `.Result` on Post/Put/Get | **High** — thread pool starvation under load |
| **Sync-over-async** | `EventGridService` — `.Result` on PostAsync | **High** |
| **Misnamed async** | `LoggingRepository.LogMessageAsync` — synchronous | Low — misleading API |
| **Controller actions** | All synchronous `IActionResult` | Medium — blocks threads during I/O |

**Evidence:**

```484:511:EmailMarketingIntegrator/EDDY.IS.EmailMarketingIntegrator.Core/Services/ActiveCampaignService.cs
            ExternalWebServiceResponse response = _externalWebServiceRepository.PostAsync(request).Result;
            // ...
            ExternalWebServiceResponse response = _externalWebServiceRepository.PutAsync(request).Result;
            // ...
            ExternalWebServiceResponse response = _externalWebServiceRepository.GetAsync(request).Result;
```

**Recommendation:** Convert entire call chain to async/await.

---

## Blocking Calls

All HTTP I/O in Core services blocks via `.Result`. This is the primary performance concern.

---

## Database Performance

| Factor | Assessment |
|--------|------------|
| DbContext lifetime | **Transient** — new context per injection; may open multiple connections per request if multiple repos injected | 
| Connection pooling | Default SQL Server pooling applies |
| Query patterns | Simple PK/FK lookups — efficient |
| Views | Pre-joined institution data — good pattern |
| Stored procedures | Single SP call per bulk custom field operation |

**Recommendation:** Change DbContext to Scoped; consider read-only context for query-heavy paths.

---

## Caching Opportunities

| Data | Cacheability | Current |
|------|-------------|---------|
| External integration config | High — changes infrequently | Queried every request |
| Integration lists | High | Queried per staging call |
| ActiveCampaign field definitions | Medium — per account | Fetched per custom field operation |
| Institution custom field views | Low — per lead | Correctly queried per lead |

**Recommendation:** Cache integration config and list mappings with short TTL (5-15 minutes).

---

## Parallelization

| Opportunity | Current | Potential |
|-------------|---------|-----------|
| Event Grid pushes (N lists) | Sequential loop | Could parallelize with caution |
| Custom field staging (N fields) | Sequential loop | Could batch instead of N events |
| Bulk custom fields endpoint | Single PUT | Already optimized |

The refactored pipeline intentionally uses per-field/per-list events for retry granularity — parallelization would conflict with this design.

---

## Hot Paths

1. **ExternalCorrespondents/Create** — Lead lookup + integration lookup + AC POST + Event Grid POST
2. **CustomFieldValues/StageCustomFieldValues** — Correspondent + AC GET fields + DB view + N Event Grid POSTs
3. **Subscriptions/SubscribeToList** — Correspondent + integration + AC POST

Each hot path involves 2-4 synchronous HTTP calls (AC + Event Grid) plus 1-3 DB queries.

---

## Performance Recommendations (Ranked)

| Priority | Recommendation | Impact |
|----------|---------------|--------|
| P0 | Async/await throughout | Prevents thread pool exhaustion |
| P1 | Scoped DbContext | Reduces connection overhead |
| P1 | Cache integration config | Reduces DB queries |
| P2 | Batch Event Grid events | Reduces HTTP overhead |
| P2 | Use `SetMultipleCustomFieldValues` instead of per-field staging where possible | Reduces pipeline steps |
| P3 | HttpClient named clients with Polly retry | Resilience, not raw speed |
