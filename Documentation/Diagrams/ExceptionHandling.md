# Exception Handling

## Global Handlers

**No global exception handler middleware** (e.g., no `UseExceptionHandler` in production).

Development only:
```csharp
if (env.IsDevelopment())
    app.UseDeveloperExceptionPage();
```

Production unhandled exceptions outside controller try/catch would return default ASP.NET error response.

**Confidence:** High — `Startup.Configure` reviewed.

---

## Controller-Level Handling

All controllers follow the same pattern:

```csharp
try
{
    // service call
    return StatusCode(statusCode, JsonConvert.SerializeObject(new { Successful = successful }));
}
catch (Exception ex)
{
    _logger.LogException(ex, contextMessage, serializedRequest);
    return StatusCode(StatusCodes.Status500InternalServerError);
}
```

**Characteristics:**
- HTTP 500 with **empty body** on exception
- Exception details logged to EddyLogging (not returned to caller)
- No distinction between client errors (404, 400) and server errors at controller level

---

## Domain Exceptions

| Exception | Thrown By | Controller Handling |
|-----------|-----------|---------------------|
| `ArgumentNullException` | All services (null events) | 500 |
| `ArgumentException` | Services (invalid IDs) | 500 |
| `LeadNotFoundException` | LeadService | 500 |
| `CorrespondentNotFoundException` | CorrespondentService, InternalCorrespondentRetrievalService | 500 |
| `EventDataMissingException` | CorrespondentService | 500 |
| `FailedWebRequestException` | ActiveCampaignService | 500 |
| `InvalidWebServiceResponseException` | ActiveCampaignService | 500 |
| `ExternalIntegrationNotFoundException` | Defined but never thrown | N/A |

**Issue:** Business exceptions that should be 404/400 are returned as 500.

---

## Middleware

`EventGridHandshakeMiddleware` — handles validation code; no exception handling.

---

## Retry Logic

| Layer | Retry |
|-------|-------|
| ActiveCampaign HTTP | None |
| Event Grid publish | None |
| Event Grid inbound | Azure platform retries webhook delivery |
| Database | None |

---

## Compensation

**No compensation/saga pattern.** If a pipeline step fails mid-chain:
- Previous steps' effects persist (AC contact created, DB row inserted)
- Failed step returns `Successful: false` or 500
- Event Grid may retry the failed webhook
- No automatic rollback of prior steps

**Example failure scenario:**
1. Internal correspondent created (DB insert succeeds)
2. Event Grid publish for `InternalCorrespondentCreated` fails
3. Downstream subscription/custom field steps never trigger
4. AC contact exists but is not subscribed — **orphaned state**

**Confidence:** High — no transaction or outbox pattern observed.

---

## Error Responses

| Scenario | HTTP | Body |
|----------|------|------|
| Success | 200 or 201 | `"{"Successful":true}"` |
| Business failure (no exception) | 200 | `"{"Successful":false}"` |
| Exception | 500 | Empty |
| Event Grid validation | 200 | `{"ValidationResponse":"..."}` |

---

## Failure Flows

```mermaid
flowchart TD
    A[Service Method] --> B{Validation OK?}
    B -->|No| C[Throw Exception]
    C --> D[Controller Catch]
    D --> E[LogException]
    E --> F[HTTP 500 empty]

    B -->|Yes| G{External API OK?}
    G -->|No| H{422 Duplicate CMU?}
    H -->|Yes| I[Resubscribe Path]
    H -->|No| J[Throw FailedWebRequestException]
    J --> D

    G -->|Yes| K[Return true]
    K --> L[HTTP 200/201 Successful:true]

    G -->|Partial| M[Return false]
    M --> N[HTTP 200 Successful:false]
```

---

## Recommendations

1. Add global exception handler middleware with structured error responses
2. Map domain exceptions to appropriate HTTP status codes
3. Implement outbox pattern for reliable event publishing
4. Add Polly retry policies for transient HTTP failures
5. Return error details to Event Grid (in body) for dead-letter diagnostics
