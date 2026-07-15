# Database Documentation

## DbContext

### EMSContext

| Property | Value |
|----------|-------|
| **Class** | `EDDY.IS.EmailMarketingIntegrator.Data.Context.EMSContext` |
| **Provider** | SQL Server via EF Core 10.0.9 |
| **Connection** | `ConnectionStrings:EMSConnection` |
| **Lifetime** | Transient (registered in Startup) |
| **Migrations** | **None in repository** — database-first scaffold |

**Evidence:** No `Migrations/` folder; `ConnectionStringCheckInPrevention.cs` indicates scaffold workflow.

---

## Entity / Table Catalog

### Tables

| EF Entity | Table | Schema | Key | Soft Delete | Audit Fields |
|-----------|-------|--------|-----|-------------|--------------|
| `Lead` | `Lead` | *(default/dbo)* | `LeadId` | No | Various status/date columns |
| `Correspondent` | `Correspondent` | `email` | `CorrespondentId` | No | None |
| `ExternalIntegration` | `ExternalIntegration` | `email` | `ExternalIntegrationId` | No | `CreatedBy/Date`, `UpdatedBy/Date` |
| `ExternalIntegrationList` | `ExternalIntegrationList` | `email` | Keyless | No | `CreatedBy/Date`, `UpdatedBy/Date` |
| `ActiveCampaignIntegrationDetail` | `ActiveCampaignIntegrationDetail` | `email` | Keyless (unique index on FK) | No | None |
| `ExternalIntegrationLog` | `ExternalIntegrationLog` | `email` | `LogId` | No | `CreatedDate` |

### Views (Keyless EF Entities)

| EF Entity | View | Schema | Purpose |
|-----------|------|--------|---------|
| `VW_ExternalIntegrationLead` | `VW_ExternalIntegrationLead` | `email` | Combined lead + integration + correspondent read model |
| `VwEvergladesActiveCampaignCustomFieldValues` | `VW_EvergladesActiveCampaignCustomFieldValues` | `email` | Everglades custom fields |
| `VwCHCPActiveCampaignCustomFieldValues` | `VW_CHCPActiveCampaignCustomFieldValues` | `email` | CHCP custom fields |
| `VwPostActiveCampaignCustomFieldValues` | `VW_PostActiveCampaignCustomFieldValues` | `email` | Post University custom fields |

---

## Relationships

```mermaid
erDiagram
    Lead ||--o{ Correspondent : "has"
    ExternalIntegration ||--o{ Correspondent : "owns"
    ExternalIntegration ||--o| ActiveCampaignIntegrationDetail : "has credentials"
    ExternalIntegration ||--o{ ExternalIntegrationList : "has lists"

    Lead {
        bigint LeadId PK
        decimal ISLeadId
        int InstitutionId
        string Email
        string FirstName
        string LastName
    }

    Correspondent {
        int CorrespondentId PK
        bigint LeadId FK
        int ExternalCorrespondentId
        int ExternalIntegrationId FK
    }

    ExternalIntegration {
        int ExternalIntegrationId PK
        int InstitutionId
        bool IsEnabled
        string CreateSPName
        string UpdateSPName
        bool SendEmptyValues
    }

    ActiveCampaignIntegrationDetail {
        int ExternalIntegrationId FK
        string AccountName
        string APIKey
    }

    ExternalIntegrationList {
        int ExternalIntegrationId FK
        int ExternalListId
        bool IsEnabled
    }

    ExternalIntegrationLog {
        int LogId PK
        string LogCategory
        string Message
        string Request
        string Response
        datetime CreatedDate
    }
```

**Foreign keys (from fluent config):**
- `FK__Correspon__LeadI__43F60EC8` — Correspondent.LeadId → Lead.LeadId
- `FK__Correspon__Exter__44EA3301` — Correspondent.ExternalIntegrationId → ExternalIntegration.ExternalIntegrationId
- `FK__ActiveCam__Exter__47C69FAC` — ActiveCampaignIntegrationDetail.ExternalIntegrationId → ExternalIntegration.ExternalIntegrationId
- `FK__ExternalI__Exter__4AA30C57` — ExternalIntegrationList.ExternalIntegrationId → ExternalIntegration.ExternalIntegrationId

**Confidence:** High for FK names (from scaffold); relationship cardinality inferred from EF navigation properties.

---

## Indexes

| Index | Table | Column(s) | Type |
|-------|-------|-----------|------|
| `UQ__ActiveCa__4B01FE11C61D4848` | ActiveCampaignIntegrationDetail | ExternalIntegrationId | Unique |
| PK__External__5E54864881A023F3 | ExternalIntegrationLog | LogId | Primary |

Other indexes may exist in DB but are not explicitly configured in EF beyond PKs.

---

## Stored Procedures

**Not defined in codebase.** Referenced dynamically by name:

| Config Column | Usage |
|---------------|-------|
| `ExternalIntegration.CreateSPName` | Custom field data for Create action |
| `ExternalIntegration.UpdateSPName` | Custom field data for Update action |

**Execution:** `GenericRepository.GetDynamicSPResult(spName, emsLeadId)` via ADO.NET with parameter `@leadId` (SqlDbType.Int).

**Confidence:** High — from `GenericRepository.cs` and `CustomFieldValueCreationService.cs`.

---

## Views

All views are in `email` schema. Definitions are **not in repository** — managed by DBAs.

| View | Consumed By |
|------|-------------|
| `VW_ExternalIntegrationLead` | `GenericRepository`, `ActiveCampaignExternalIntegrationRepository` |
| `VW_EvergladesActiveCampaignCustomFieldValues` | `ActiveCampaignInstitututionCustomFieldsRepository` (institution 138) |
| `VW_CHCPActiveCampaignCustomFieldValues` | Same repository (institution 139) |
| `VW_PostActiveCampaignCustomFieldValues` | Same repository (institution 140) |

---

## Functions, Triggers

**Not referenced in codebase.** Confidence: High that none are invoked from this application (may exist in DB for view definitions).

---

## Migration History

**None.** Schema changes are applied directly to SQL Server; EF model refreshed via scaffold.

---

## Soft Delete Strategy

**None implemented.** Records are inserted/updated; no `IsDeleted` flags observed on entities.

---

## Audit Fields

| Table | Audit Columns |
|-------|---------------|
| `ExternalIntegration` | `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate` |
| `ExternalIntegrationList` | `CreatedBy`, `CreatedDate`, `UpdatedBy`, `UpdatedDate` |
| `ExternalIntegrationLog` | `CreatedDate` |
| `Correspondent` | None |
| `Lead` | Various operational dates (not integration audit) |

---

## Secondary Database: EddyLogging

| Property | Value |
|----------|-------|
| **Connection** | `ConnectionStrings:EddyLoggingConnection` |
| **Access** | Via `EDDY.IS.NetCoreLogging.NetCoreLogger` (not EF) |
| **Purpose** | Exception logging from controllers |

---

## Unused Connection: Nexus

`ConnectionStrings:NexusConnection` exists in `appsettings.json` but is **not referenced** in Startup or any service.

**Confidence:** High — grep confirms no usage.

---

## N+1 Query Risks

| Location | Risk |
|----------|------|
| `SubscriptionStagingService` | Loads lists then loops Event Grid pushes (no DB N+1) |
| `CustomFieldValueStagingService` | Loops custom fields for Event Grid (no DB N+1) |
| `CorrespondentRepository.GetCorrespondentByEMSLeadId` | Join query — single round trip |

No obvious EF N+1 patterns detected; most queries are single `FirstOrDefault` or `ToList`.
