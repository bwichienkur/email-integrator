# Configuration Reference

## appsettings.json

| Key | Type | Purpose | Example |
|-----|------|---------|---------|
| `ActiveCampaignBaseAPIUrl` | string | URL template for AC API | `https://{0}.api-us1.com/api/3/{1}` |
| `EMSEventGridDomainUrl` | string | Event Grid publish endpoint | `https://eddydev.eastus2-1.eventgrid.azure.net/api/events` |
| `EMSEventGridDomainAuthKey` | string | Auth header name | `aeg-sas-key` |
| `EMSEventGridDomainAuthToken` | string | Auth header value (SAS token) | *(secret)* |
| `VerboseLogging` | bool | Log full request/response to integration log | `false` |
| `ConnectionStrings:EMSConnection` | string | EMS database | SQL Server connection |
| `ConnectionStrings:NexusConnection` | string | Nexus database (**unused**) | SQL Server connection |
| `ConnectionStrings:EddyLoggingConnection` | string | Logging database | SQL Server connection |
| `Logging:LogLevel:Default` | string | ASP.NET log level | `Information` |
| `AllowedHosts` | string | Host filtering | `*` |

## Environment-Specific Files

| File | Overrides |
|------|-----------|
| `appsettings.Development.json` | Logging levels only |
| `appsettings.NonProd.json` | Logging levels only (identical to Development) |

## Environment Variables

Standard ASP.NET Core environment variable overrides apply:

```
ConnectionStrings__EMSConnection
ConnectionStrings__EddyLoggingConnection
ActiveCampaignBaseAPIUrl
EMSEventGridDomainUrl
EMSEventGridDomainAuthKey
EMSEventGridDomainAuthToken
VerboseLogging
ASPNETCORE_ENVIRONMENT
```

## Secrets

| Secret | Current Location | Recommended Location |
|--------|-----------------|---------------------|
| Event Grid SAS token | appsettings.json | Azure Key Vault / App Service config |
| SQL connection strings | appsettings.json | Managed Identity + Azure SQL |
| ActiveCampaign API keys | EMS database | Keep in DB; restrict DB access |

## User Secrets

User Secrets ID: `b95f567e-cd8a-4ff2-adec-35938ed97c86`

Use for local development:
```bash
dotnet user-secrets set "ConnectionStrings:EMSConnection" "..." 
```

## Feature Flags

**None implemented.** No feature flag library or configuration section.

## Configuration Binding

**No Options classes.** Configuration accessed via:

1. `Configuration.GetConnectionString()` in `Startup.cs`
2. `IConfiguration[key]` in `ConfigurationService.cs`

### AppSettingKeys (Two Classes)

| Class | Namespace | Used By |
|-------|-----------|---------|
| `AppSettingKeys` | `EDDY.IS.EmailMarketingIntegrator.API` | Startup (connection strings) |
| `AppSettingKeys` | `EDDY.IS.EmailMarketingIntegrator.Core.Enums` | ConfigurationService (all keys) |

**Recommendation:** Consolidate to single class in Core.

## ConfigurationService Properties

| Property | Config Key |
|----------|------------|
| `ActiveCampaignAPIUrl` | `ActiveCampaignBaseAPIUrl` |
| `EMSEventGridDomainUrl` | `EMSEventGridDomainUrl` |
| `EMSEventGridDomainAuthKey` | `EMSEventGridDomainAuthKey` |
| `EMSEventGridDomainAuthToken` | `EMSEventGridDomainAuthToken` |
| `VerboseLogging` | `VerboseLogging` (bool.Parse) |

**Note:** `bool.Parse` will throw if key missing or invalid.
