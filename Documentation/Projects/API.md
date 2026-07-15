# Project: EDDY.IS.EmailMarketingIntegrator.API

## Purpose

ASP.NET Core Web API host that exposes Event Grid webhook endpoints, composes dependency injection, configures middleware, and serves Swagger documentation.

## Responsibilities

- HTTP request/response handling for 17 POST endpoints
- Event Grid subscription validation middleware
- DI registration for all services, repositories, DbContext, and logging
- Swagger/OpenAPI at application root (`/`)

## Dependencies

### Project References
- `EDDY.IS.EmailMarketingIntegrator.Core`
- `EDDY.IS.EmailMarketingIntegrator.Data`

### NuGet Packages
| Package | Version | Purpose |
|---------|---------|---------|
| `EDDY.IS.NetCoreLogging` | 1.0.1 | Exception logging to EddyLogging DB |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.9 | EF tooling |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.9 | SQL Server provider |
| `Swashbuckle.AspNetCore` | 10.2.3 | Swagger UI |

## Important Classes

| Class | File | Purpose |
|-------|------|---------|
| `Program` | `Program.cs` | Host bootstrap |
| `Startup` | `Startup.cs` | DI + middleware pipeline |
| `ExternalCorrespondentsController` | `Controllers/` | External AC contact CRUD |
| `InternalCorrespondentsController` | `Controllers/` | Internal correspondent persistence |
| `SubscriptionsController` | `Controllers/` | List subscription management |
| `CustomFieldValuesController` | `Controllers/` | Custom field staging/application |
| `CorrespondentsController` | `Controllers/` | Legacy monolithic pipeline |
| `EventGridHandshakeMiddleware` | `Middleware/` | Event Grid validation handshake |
| `AppSettingKeys` | Root (API namespace) | Connection string key constants |

## Configuration

- `appsettings.json` — production-like defaults (contains secrets — see Security docs)
- `appsettings.Development.json` — logging overrides only
- `appsettings.NonProd.json` — logging overrides only
- User Secrets ID: `b95f567e-cd8a-4ff2-adec-35938ed97c86`

## External Services

- Consumed indirectly via Core/Data services (ActiveCampaign, Event Grid, SQL Server)

## Folder Documentation

### `Controllers/`
- **Pattern:** Thin controllers — deserialize event, delegate to service, return JSON string
- **Common pattern:** try/catch → `NetCoreLogger.LogException` → 500 empty body
- **Quirk:** Response body is `JsonConvert.SerializeObject(...)` producing a quoted JSON string

### `Middleware/`
- **Pattern:** ASP.NET Core middleware with extension method
- **EventGridHandshakeMiddleware:** Reads entire request body; short-circuits validation requests

### `Properties/`
- Launch settings, Azure publish profiles (Web Deploy, Zip Deploy), ARM templates

## Potential Improvements

1. Add authentication (API key or Event Grid signature validation)
2. Return typed JSON objects instead of serialized strings
3. Process all events in array, not just first
4. Migrate to minimal hosting model (.NET 6+ style)
5. Remove direct Data project reference; use extension method for DI registration
6. Fix copy-paste errors in `CustomFieldValuesController` exception logging
7. Update stale `launchSettings.json` launchUrl (`weatherforecast`)
