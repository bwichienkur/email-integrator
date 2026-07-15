# Logging

## Dual Logging System

This application uses **two separate logging mechanisms**:

| System | Purpose | Destination | Used By |
|--------|---------|-------------|---------|
| `ILoggingService` | Integration activity logging | `email.ExternalIntegrationLog` table | Core services |
| `NetCoreLogger` | Exception logging | EddyLogging SQL database | API controllers |

---

## ILoggingService

**Implementation:** `LoggingService` → `LoggingRepository`

**Methods:**
- `LogMessage(category, message)` — text only
- `LogMessage(category, message, request, response)` — with serialized payloads

**Categories:** `LogCategory` constants — Trace, Debug, Info, Warning, Error

**Behavior:**
- Skips null/whitespace category or message
- Serializes request/response objects to JSON via Newtonsoft.Json
- Writes to `email.ExternalIntegrationLog` via EF Core

**Verbose mode:** When `VerboseLogging=true`, `ActiveCampaignService` logs full request/response on success and failure.

---

## NetCoreLogger

**Package:** `EDDY.IS.NetCoreLogging` v1.0.1

**Registration:**
```csharp
services.AddScoped(provider => new NetCoreLogger(eddyLoggingConnectionString, "EmailIntegrator"));
```

**Usage:** Controller catch blocks:
```csharp
_logger.LogException(ex, $"Controller: {nameof(...)}, Method: {nameof(...)}", eventJson);
```

---

## ASP.NET Core Logging

Standard `ILogger<T>` from framework is **not used** in services or controllers.

`appsettings.json` configures default log levels:
- Default: Information
- Microsoft: Warning

---

## Serilog / NLog / Application Insights

**Not used** in this solution.

**Confidence:** High — no package references or configuration.

---

## Structured Logging

Partial — integration log stores category + message + optional JSON request/response. No correlation IDs.

---

## Correlation IDs

**Not implemented.** No `X-Correlation-ID` header propagation or `Activity` tracking.

Event Grid event `id` field could serve as correlation ID but is not propagated to logs.

---

## Recommendations

1. Consolidate to single logging pipeline
2. Add correlation ID middleware (propagate Event Grid event ID)
3. Add Application Insights for Azure deployment
4. Redact PII from verbose request/response logs
5. Use `ILogger<T>` standard pattern alongside or replacing custom logging
