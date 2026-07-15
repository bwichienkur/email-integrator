# Workflow Diagrams

## Refactored Pipeline (Primary)

```mermaid
sequenceDiagram
    autonumber
    participant Source as Lead Source / EMS
    participant EG as Azure Event Grid
    participant Ext as ExternalCorrespondents
    participant Int as InternalCorrespondents
    participant Sub as Subscriptions
    participant CF as CustomFieldValues
    participant AC as ActiveCampaign
    participant DB as EMS Database

    Source->>EG: LeadDeliveredEvent
    EG->>Ext: POST /Create
    Ext->>DB: Get Lead + Integration
    Ext->>AC: POST /contacts
    Ext->>EG: ExternalCorrespondentCreated

    EG->>Int: POST /Create
    Int->>DB: INSERT Correspondent
    Int->>EG: InternalCorrespondentCreated

    par Subscriptions
        EG->>Sub: POST /StageListSubscriptions
        Sub->>DB: Get Lists
        Sub->>EG: ListSubscriptionStaged (x N)
        EG->>Sub: POST /SubscribeToList
        Sub->>AC: POST /contactLists
    and Custom Fields
        EG->>CF: POST /StageCustomFieldValues
        CF->>DB: Get Custom Fields
        CF->>AC: GET /fields
        CF->>EG: CustomFieldValueStaged (x N)
        EG->>CF: POST /SetCustomFieldValue
        CF->>AC: POST /fieldValues
    end
```

## EMS Pipeline

```mermaid
sequenceDiagram
    participant EG as Event Grid
    participant Ext as ExternalCorrespondents
    participant Int as InternalCorrespondents
    participant CF as CustomFieldValues
    participant AC as ActiveCampaign
    participant DB as EMS Database

    EG->>Ext: POST /CreateEMS
    Ext->>DB: VW_ExternalIntegrationLead
    Ext->>AC: POST /contacts
    Ext->>EG: EMSExternalCorrespondentCreated

    EG->>Int: POST /CreateEMS
    Int->>DB: INSERT Correspondent
    Int->>EG: EMSInternalCorrespondentCreated

    Note over CF: Subscriptions follow same as refactored pipeline

    EG->>CF: POST /SetMultipleCustomFieldValues
    CF->>DB: Execute CreateSP/UpdateSP
    CF->>AC: PUT /contacts/{id}
```

## Legacy Pipeline

```mermaid
sequenceDiagram
    participant EG as Event Grid
    participant Corr as CorrespondentsController
    participant AC as ActiveCampaign
    participant DB as EMS Database

    EG->>Corr: POST /Create
    Corr->>DB: Get Lead
    Corr->>AC: Create Contact
    Corr->>EG: CorrespondentCreated (topic: externalemailcorrespondent)

    EG->>Corr: POST /StageListSubscriptions
    Corr->>EG: ListSubscriptionStaged (topic: externalemaillist)

    EG->>Corr: POST /SubscribeToList
    Corr->>AC: Add to List
    Corr->>EG: SubscribedToList (topic: externalemaillist)

    EG->>Corr: POST /StageCustomFieldValues
    Corr->>EG: CustomFieldValueStaged (topic: activecampaigncustomfieldvalue)

    EG->>Corr: POST /SetCustomFieldValue
    Corr->>AC: Set Field Value
```

## Unsubscribe Flow

```mermaid
sequenceDiagram
    participant EG as Event Grid
    participant Sub as SubscriptionsController
    participant DB as EMS Database
    participant AC as ActiveCampaign

    EG->>Sub: POST /UnsubscribeByEMSLeadId
    Sub->>DB: Get Correspondent by EMS Lead ID
    Sub->>DB: Get Integration Lists
    loop Each List
        Sub->>AC: POST contactLists (status=2)
    end
```

## Authentication Flow

```mermaid
flowchart TD
    A[HTTP Request] --> B{ValidationCode in body?}
    B -->|Yes| C[Return ValidationResponse]
    B -->|No| D[Route to Controller]
    D --> E{Exception?}
    E -->|Yes| F[Log to EddyLogging]
    F --> G[HTTP 500 empty body]
    E -->|No| H[HTTP 200/201 with Successful flag]

    style C fill:#lightgreen
    style G fill:#lightcoral
```

**Note:** No authentication gate exists in this flow.

## Request Lifecycle

```mermaid
flowchart LR
    A[Kestrel] --> B[HTTPS Redirect]
    B --> C[Swagger - skipped for API calls]
    C --> D[Routing]
    D --> E[Authorization - no-op]
    E --> F[EventGridHandshake]
    F --> G[Controller Action]
    G --> H[Service Layer]
    H --> I{Needs DB?}
    I -->|Yes| J[Repository / EF]
    I -->|No| K[HTTP Repository]
    J --> L[SQL Server]
    K --> M[ActiveCampaign / Event Grid]
    H --> G
    G --> N[JSON Response]
```

## Data Flow Overview

```mermaid
flowchart TB
    subgraph Inbound
        EG[Event Grid Events]
    end

    subgraph API [ASP.NET Core API]
        C[Controllers]
        S[Services]
    end

    subgraph Data
        EF[EF Core - EMSContext]
        ADO[ADO.NET - Stored Procs]
        HTTP[HttpClient]
    end

    subgraph Storage
        SQL[(EMS SQL Server)]
        LOG[(EddyLogging)]
    end

    subgraph External
        AC[ActiveCampaign API]
        EGOUT[Event Grid Publish]
    end

    EG --> C --> S
    S --> EF --> SQL
    S --> ADO --> SQL
    S --> HTTP --> AC
    S --> HTTP --> EGOUT
    C --> LOG
```

## Background Processing

**No background processing exists in this application.**

All work is triggered by inbound HTTP requests from Event Grid. There are no:
- Hosted Services
- Hangfire jobs
- Quartz schedulers
- Azure Functions
- Timer triggers
- Message queue consumers

Event Grid itself provides retry semantics for failed webhook deliveries.

## Class Diagram — Core Domain

```mermaid
classDiagram
    class Lead {
        +long LeadId
        +decimal ISLeadId
        +string Email
        +int InstitutionId
    }

    class Correspondent {
        +int CorrespondentId
        +long LeadId
        +int ExternalCorrespondentId
        +int ExternalIntegrationId
    }

    class ExternalIntegration {
        <<abstract>>
        +int ExternalIntegrationId
        +int InstitutionId
        +string CreateSPName
        +string UpdateSPName
        +bool SendEmptyValues
    }

    class ActiveCampaignExternalIntegration {
        +string AccountName
        +string APIKey
    }

    class ExternalIntegrationList {
        +int ExternalIntegrationId
        +int ExternalListId
    }

    ExternalIntegration <|-- ActiveCampaignExternalIntegration
    Lead "1" --> "*" Correspondent
    ExternalIntegration "1" --> "*" Correspondent
    ExternalIntegration "1" --> "*" ExternalIntegrationList
```

## Dependency Graph — Projects

```mermaid
graph BT
    Core[Core Library]
    Data[Data Library]
    API[API Web App]
    Test[Test Project]

    Data --> Core
    API --> Core
    API --> Data
    Test --> Core
    Test --> Data
```

## Design Patterns

See [DesignPatterns.md](./DesignPatterns.md)
