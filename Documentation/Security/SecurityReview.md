# Security Review

## Authentication

| Finding | Severity | Details |
|---------|----------|---------|
| No authentication configured | **Critical** | `Startup.cs` calls `UseAuthorization()` without `AddAuthentication()` |
| No `[Authorize]` attributes | **Critical** | All 17 endpoints are anonymous |
| No Event Grid signature validation | **High** | Only validation handshake middleware; no HMAC verification of deliveries |

**Recommendation:** Implement Azure Event Grid webhook validation (subscription keys or Azure AD), or API key middleware. Restrict App Service access via IP restrictions/VNet integration.

**Evidence:**

```68:72:EmailMarketingIntegrator/EDDY.IS.EmailMarketingIntegrator/Startup.cs
            app.UseRouting();

            app.UseAuthorization();

            app.UseEventGridHandshake();
```

---

## Authorization

No roles, policies, or claims-based authorization exists.

**Risk:** Any caller who can reach the API can trigger lead sync, list subscriptions, and custom field updates.

---

## Secrets & Credentials

| Finding | Severity | Location |
|---------|----------|----------|
| Event Grid SAS token in appsettings | **Critical** | `appsettings.json:5` |
| SQL connection strings in appsettings | **High** | `appsettings.json:8-10` |
| ActiveCampaign API keys in database | **Medium** | `email.ActiveCampaignIntegrationDetail.APIKey` |
| User Secrets ID configured but secrets in repo | **High** | API csproj + appsettings |

**Recommendation:** Move all secrets to Azure Key Vault or App Service configuration; rotate exposed tokens; use managed identity for SQL where possible.

---

## Injection Risks

| Vector | Risk | Mitigation |
|--------|------|------------|
| **SQL injection** | Medium | EF Core parameterized queries for LINQ; SP name from DB config (not user input) — `@leadId` parameterized in `GenericRepository` |
| **SP name injection** | Low-Medium | SP names come from `ExternalIntegration` table (admin-configured, not HTTP input) |
| **JSON deserialization** | Low | Typed DTOs; no dynamic user-controlled type selection |

**Confidence:** High for SQL — ADO.NET uses parameters; SP name is admin-controlled.

---

## Authorization Gaps

- No per-institution access control
- No rate limiting
- No request size limits configured
- Unsubscribe endpoint can be triggered by anyone

---

## Input Validation

| Area | Status |
|------|--------|
| Service-layer guard clauses | Good — null checks, ID validation |
| Controller model validation | Minimal — relies on `[ApiController]` auto 400 |
| Event array processing | Weak — only first event; null array may cause NRE → 500 |
| Email format validation | None before AC API call |

---

## CSRF

Not applicable — API uses POST with JSON bodies, no cookie-based auth. No anti-forgery tokens needed given current design (but auth is still missing).

---

## XSS

Not applicable — no HTML rendering; JSON API only.

---

## SSRF

| Vector | Risk |
|--------|------|
| ActiveCampaign URL | Low — constructed from config template + DB account name |
| Event Grid URL | Low — from configuration only |
| Event Grid validation URL | **Not followed** — middleware only returns validation code, does not fetch ValidationUrl |

---

## Open Redirects

None identified — no redirect responses.

---

## Privilege Escalation

No user roles exist. Application service account has DB write access to EMS — compromise of API grants full integration capabilities.

---

## Dependency Vulnerabilities

| Package | Version | Notes |
|---------|---------|-------|
| Newtonsoft.Json | 13.0.4 | Monitor for CVEs |
| System.Data.SqlClient | 4.9.1 | Legacy; consider Microsoft.Data.SqlClient |
| EF Core | 10.0.9 | Current |

**Recommendation:** Run `dotnet list package --vulnerable` in CI.

---

## Rate Limiting

**None implemented.**

**Recommendation:** Add ASP.NET Core rate limiting middleware; configure Event Grid retry policies awareness.

---

## PII Handling

| Data | Storage | Transmission |
|------|---------|--------------|
| Email, name, phone | EMS DB, AC API, integration log table | HTTPS to AC and Event Grid |
| Request/response in logs | `ExternalIntegrationLog.Request/Response`, EddyLogging | May contain full PII payloads when verbose |

**Recommendation:** Redact PII in logs; implement log retention policies; review `VerboseLogging` in production.

---

## Recommendations Summary

| Priority | Action |
|----------|--------|
| P0 | Remove secrets from source control; rotate exposed credentials |
| P0 | Add authentication (Event Grid webhook validation minimum) |
| P1 | Restrict network access (App Service IP restrictions) |
| P1 | Add rate limiting |
| P2 | PII redaction in logs |
| P2 | Dependency vulnerability scanning in CI |
