# Authentication & Authorization

## Current State

**No authentication or authorization is implemented.**

The application registers authorization middleware without configuring any authentication scheme:

```csharp
// Startup.Configure — present
app.UseAuthorization();

// Startup.ConfigureServices — absent
// services.AddAuthentication(...)
```

No controller action uses `[Authorize]`, `[AllowAnonymous]`, or policy attributes.

**Confidence:** High — verified in `Startup.cs` and all controller files.

---

## Expected Security Model (Inferred)

Based on deployment to Azure App Service and Event Grid integration pattern:

1. **Network isolation** — App Service access restrictions limit callers to Azure Event Grid IPs
2. **Event Grid subscription** — Only configured subscriptions deliver events
3. **HTTPS** — `UseHttpsRedirection()` enforced

**Confidence:** Medium — inferred from architecture; not documented in code.

---

## Event Grid Handshake

The only Event Grid-specific security mechanism is subscription validation:

```mermaid
sequenceDiagram
    participant EG as Azure Event Grid
    participant MW as EventGridHandshakeMiddleware
    participant API as Controller

    EG->>MW: POST with validationCode
    MW->>EG: {"ValidationResponse":"code"}
    Note over API: Controller never reached

    EG->>MW: POST with business event
    MW->>API: Forward request
    API->>API: Process event
```

**Limitation:** This validates subscription creation only. It does **not** validate subsequent event deliveries.

---

## JWT / Cookies / Claims / Roles / Policies

| Mechanism | Status |
|-----------|--------|
| JWT Bearer | Not used |
| Cookies | Not used |
| Claims | Not used |
| Roles | Not defined |
| Policies | Not defined |
| Permission model | Not defined |

---

## ActiveCampaign Authentication

Per-integration API token sent as HTTP header:

```
Api-Token: {APIKey from ActiveCampaignIntegrationDetail}
```

Stored in EMS database, not in application config.

---

## Recommendations

1. **Implement Event Grid webhook validation** using Microsoft.Azure.EventGrid or manual `aeg-signature` header verification
2. **Add API key middleware** as defense-in-depth for non-Event Grid callers
3. **Use Azure Managed Identity** for SQL Server connections in Azure
4. **Document** expected network security controls in deployment runbook
