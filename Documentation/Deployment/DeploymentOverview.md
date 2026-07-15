# Deployment Documentation

## Build Process

### Local Build

```bash
cd EmailMarketingIntegrator
dotnet restore EDDY.IS.EmailMarketingIntegrator.sln
dotnet build EDDY.IS.EmailMarketingIntegrator.sln -c Release
dotnet test EDDY.IS.EmailMarketingIntegrator.sln -c Release
```

### CI Pipeline

**File:** `ci-pipelines.yaml`

| Property | Value |
|----------|-------|
| **Trigger** | `feature/*` branches |
| **PR trigger** | `development`, `qa`, `uat` |
| **Pool** | Windows "Back Office" |
| **Template** | `pipelines/templates/appservice-build.yaml@PipelineTemplates` |
| **Solution** | `EmailMarketingIntegrator\EDDY.IS.EmailMarketingIntegrator.sln` |
| **Configuration** | Release |
| **Publish profile** | NonProd |
| **NuGet config** | `nuget.config` |

**Note:** `azure-pipelines.yaml` in repo root targets a different app (`DataExchange`) — not this solution.

---

## Deployment Targets

### Azure App Service (Primary)

| Property | Value |
|----------|-------|
| **App name** | `waeddyextemailmarketingdev` |
| **URL** | `https://waeddyextemailmarketingdev.azurewebsites.net` |
| **Resource group** | `RG-ISServices` |
| **Region** | eastus2 |
| **Methods** | Web Deploy (MSDeploy), Zip Deploy |

**Publish profile:** `Properties/PublishProfiles/waeddyextemailmarketingdev - Web Deploy.pubxml`

### IIS FileSystem (Alternate)

| Property | Value |
|----------|-------|
| **Path** | `C:\Deploy\EMS1669\EmailIntegrator` |
| **Profile** | `NonProd.pubxml` |
| **Method** | FileSystem publish |

---

## Infrastructure

```mermaid
graph TB
    subgraph Azure
        EG[Azure Event Grid Domain]
        AS[App Service - EmailMarketingIntegrator]
    end

    subgraph OnPrem_or_Azure_SQL
        EMS[(EMS SQL Server)]
        LOG[(EddyLogging SQL)]
    end

    subgraph External
        AC[ActiveCampaign API]
    end

    EG -->|Webhook POST| AS
    AS -->|EF Core / ADO.NET| EMS
    AS -->|NetCoreLogger| LOG
    AS -->|HTTPS REST| AC
    AS -->|Publish events| EG
```

---

## Docker / Kubernetes

**Not used.** No Dockerfile or Kubernetes manifests in repository.

**Confidence:** High.

---

## Environment Promotion

| Environment | Evidence |
|-------------|----------|
| Development | `appsettings.Development.json`, Azure dev App Service |
| NonProd | `appsettings.NonProd.json`, `NonProd.pubxml` |
| QA/UAT | CI PR triggers to `qa`, `uat` branches |
| Production | **Not documented in repo** — inferred from branch strategy |

Environment-specific settings expected to be overridden via Azure App Service Configuration or IIS transforms — only logging overrides exist in repo config files.

---

## Configuration Differences by Environment

| Setting | Development | NonProd | Production (inferred) |
|---------|-------------|---------|----------------------|
| Logging level | Debug/Information | Same as dev | Information/Warning |
| Connection strings | Local/trusted | Azure SQL or on-prem | Azure SQL with managed identity |
| Event Grid URL | Dev domain (`eddydev`) | NonProd domain | Prod domain |
| VerboseLogging | false | false | false (must remain false) |
| Swagger | Enabled at `/` | Likely enabled | Should be disabled |

---

## Deployment Checklist

1. Configure connection strings in App Service settings (EMS, EddyLogging)
2. Configure Event Grid URL and auth token
3. Configure `ActiveCampaignBaseAPIUrl` (usually same across environments)
4. Ensure Event Grid subscriptions point to correct API endpoints
5. Verify `email` schema tables/views/SPs exist in target EMS database
6. Verify ActiveCampaign integration records per institution
7. Disable Swagger in production
8. Configure IP restrictions on App Service

---

## NuGet Feed

Private feed configured in `nuget.config` (required for `EDDY.IS.NetCoreLogging` package).

---

## Target Framework

**.NET 10.0** — ensure App Service runtime supports net10.0 or use self-contained deployment.

**Confidence:** Medium on Azure runtime support — verify with hosting team.
