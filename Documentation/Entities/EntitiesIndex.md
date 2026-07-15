# Entity Documentation

Entities exist in two layers:
- **Core entities** (`Core/Entities/`) — domain models used by services
- **Data entities** (`Data/Context/`) — EF scaffold models mapped to SQL tables/views

This document covers Core entities. Data entities mirror database schema.

---

## Lead

| Property | Value |
|----------|-------|
| **Purpose** | Represents a prospective student lead in EMS |
| **File** | `Core/Entities/Lead.cs` |

| Property | Type | Business Meaning |
|----------|------|------------------|
| `LeadId` | long | EMS internal lead ID |
| `ISLeadId` | decimal | Information Systems lead ID (external source) |
| `FirstName`, `LastName` | string | Contact name |
| `Email` | string | Primary email (AC contact key) |
| `Phone1` | string | Primary phone |
| `InstitutionId` | int | School/institution identifier |

**Relationships:** One lead may have multiple `Correspondent` records (different integrations).

**Validation:** Validated in `LeadService` — throws `LeadNotFoundException`, `ArgumentException` for invalid IDs.

**Lifecycle:** Read-only in this application; created/updated by EMS.

---

## Correspondent

| Property | Value |
|----------|-------|
| **Purpose** | Cross-system identity map: EMS lead ↔ ActiveCampaign contact |
| **File** | `Core/Entities/Correspondent.cs` |

| Property | Type | Business Meaning |
|----------|------|------------------|
| `CorrespondentId` | int | Internal mapping ID (PK) |
| `LeadId` | long | FK to Lead |
| `ExternalCorrespondentId` | int | ActiveCampaign contact ID |
| `ExternalIntegrationId` | int | FK to integration config |

**Relationships:** Belongs to one Lead and one ExternalIntegration.

**Lifecycle:** Created by `InternalCorrespondentCreationService`; updated by `InternalCorrespondentService.UpdateCorrespondentLead`.

---

## ExternalIntegration (abstract)

| Property | Value |
|----------|-------|
| **Purpose** | Base configuration for an institution's email marketing integration |
| **File** | `Core/Entities/ExternalIntegration.cs` |
| **Implements** | `IExternalIntegration` |

| Property | Type | Business Meaning |
|----------|------|------------------|
| `ExternalIntegrationId` | int | PK |
| `InstitutionId` | int | Institution this integration serves |
| `CreateSPName` | string | SP for create-time custom fields |
| `UpdateSPName` | string | SP for update-time custom fields |
| `SendEmptyValues` | bool | Whether to send empty strings to AC |

---

## ActiveCampaignExternalIntegration

| Property | Value |
|----------|-------|
| **Purpose** | ActiveCampaign-specific integration credentials |
| **File** | `Core/Entities/ActiveCampaignExternalIntegration.cs` |
| **Extends** | `ExternalIntegration` |

| Property | Type | Business Meaning |
|----------|------|------------------|
| `AccountName` | string | AC account subdomain (URL template `{0}`) |
| `APIKey` | string | AC API token |

---

## ExternalIntegrationList

| Property | Type | Business Meaning |
|----------|------|------------------|
| `ExternalIntegrationId` | int | Integration FK |
| `ExternalListId` | int | ActiveCampaign list ID |

Used to determine which lists a new contact should be subscribed to.

---

## ActiveCampaign API Models

### ActiveCampaignContact
Contact payload: `Id`, `FirstName`, `LastName`, `Email`, `Phone`

### ActiveCampaignContactWithCustomFields
Extends contact with `FieldValues` list for bulk update.

### ActiveCampaignContactList
List membership: `List` (id), `Contact` (id), `Status` (1=subscribed, 2=unsubscribed)

### ActiveCampaignCustomField
Field definition: `Id`, `Title`

### ActiveCampaignCustomFieldValue
Field value: `Contact`, `Field`, `Value`

### ActiveCampaignError
API error: `Title`, `Detail`, `Code`

---

## Institution Custom Field Entities

All implement `IActiveCampaignInstitutionCustomFields` (marker interface).

### EvergladesCustomFields (Institution 138)
15 fields: LeadID, Organization, Location, LeadState (hardcoded "Delivered"), LeadStatus ("Ok"), address fields, Program, GradYear, DateCreated, etc.

### CHCPCustomFields (Institution 139)
11 fields: CreateDate, LeadID, ISLeadID, ZipCode, Program, DegreeType, Campus, Modality, LeadSource, DupePhoneNumber

### PostCustomFields (Institution 140)
8 fields: Program, currentlyhighschool, MobilePhone, Zip, parent contact fields

**Note:** Post fields loaded from DB view but mapped to AC via `DynamicCustomFieldValuesMapper`, not `PostCustomFieldValuesMapper`.

---

## Data Layer EF Entities

See [Database/DatabaseOverview.md](../Database/DatabaseOverview.md) for table/view mapping.

Key difference: Data `Lead` entity has ~30+ columns (full EMS schema); Core `Lead` has 7 properties (integration subset).
