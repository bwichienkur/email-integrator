# Design Patterns

Patterns identified in the codebase with implementation references.

---

## Repository Pattern

**Purpose:** Abstract data access behind interfaces defined in Core.

**Implementation:**
- Interfaces: `Core/Interfaces/Repositories/I*.cs`
- Implementations: `Data/Repositories/*.cs`
- Registered in `Startup.ConfigureDependencies`

**Example:** `CorrespondentRepository` implements `ICorrespondentRepository`, uses `EMSContext` for EF operations.

---

## Factory Pattern

**Purpose:** Select institution-specific custom field mapper at runtime.

**Implementation:** `CustomFieldValuesMapperFactory.GetCustomFieldValuesMapper()`

```15:33:EmailMarketingIntegrator/EDDY.IS.EmailMarketingIntegrator.Core/Factories/CustomFieldValuesMapperFactory.cs
        public ICustomFieldValuesMapper GetCustomFieldValuesMapper(CustomFieldValuesMapperInput customFieldValuesMapperInput)
        {
            ICustomFieldValuesMapper mapper = null;

            if (customFieldValuesMapperInput.InstitutionId == (int)Institutions.EvergladesUniversity)
            {
                mapper = new EvergladesCustomFieldValuesMapper(...);
            }
            else if (customFieldValuesMapperInput.InstitutionId == (int)Institutions.CHCP)
            {
                mapper = new CHCPCustomFieldValuesMapper(...);
            }
            else
            {
                mapper = new DynamicCustomFieldValuesMapper(...);
            }

            return mapper;
        }
```

---

## Strategy Pattern

**Purpose:** Institution-specific custom field retrieval and mapping.

**Implementation:**
- DB strategy: `ActiveCampaignInstitututionCustomFieldsRepository` switches on `Institutions` enum
- Mapping strategy: Everglades, CHCP, Dynamic mappers implement `ICustomFieldValuesMapper`

---

## Template Method Pattern

**Purpose:** Shared custom field mapping logic with institution-specific field lists.

**Implementation:** `BaseCustomFieldValuesMapper` (abstract) defines `BuildCustomFieldMap()` and `AddActiveCampaignCustomFieldValue()`; subclasses implement `Map()`.

---

## Data Transfer Object (DTO) / Anti-Corruption Layer

**Purpose:** Isolate ActiveCampaign API shapes from domain entities.

**Implementation:**
- `DTO/Requests/ActiveCampaign*.cs` — API request wrappers
- `DTO/Responses/ActiveCampaign*.cs` — API response models
- `DTO/AzureEvents/*.cs` — Event Grid contracts

---

## Middleware Pattern

**Purpose:** Cross-cutting Event Grid subscription validation.

**Implementation:** `EventGridHandshakeMiddleware` with `UseEventGridHandshake()` extension method.

---

## Dependency Injection

**Purpose:** Compose services and repositories with scoped lifetimes.

**Implementation:** Standard ASP.NET Core DI in `Startup.ConfigureDependencies`.

---

## Facade Pattern

**Purpose:** Simplify complex subsystem interactions.

**Implementation:**
- `LeadService` — facade over `ILeadRepository`
- `LoggingService` — facade over `ILoggingRepository`
- `ActiveCampaignService` — facade over all AC API operations ( arguably too broad)

---

## Event-Driven Choreography

**Purpose:** Decouple pipeline steps via Event Grid events.

**Implementation:** Each service completes one step and publishes the next event type. No central orchestrator.

**Not present:** Saga pattern, process manager, or outbox pattern.

---

## Unit of Work

**Not implemented.** Each repository calls `SaveChanges()` independently. No transaction coordination across repositories.

---

## Specification Pattern

**Not implemented.**

---

## Mediator / CQRS

**Not implemented.** Services called directly from controllers.

---

## Observer Pattern

**Loosely approximated** by Event Grid pub/sub — publishers don't know subscribers.

---

## Adapter Pattern

**Implementation:** `ExternalWebServiceRepository` adapts `HttpClient` to `IExternalWebServiceRepository` interface used by services.

---

## Builder Pattern

**Not formally implemented.** URL and request building done inline in `ActiveCampaignService.BuildExternalWebServiceRequest()`.

---

## Decorator Pattern

**Not implemented.**

---

## Unit of Work / Outbox (Missing — Recommended)

For reliable event publishing, an outbox pattern would ensure DB writes and Event Grid publishes are consistent. Currently, if Event Grid publish fails after DB insert, state is inconsistent.

**Confidence:** High — no transaction wrapping observed between repository save and EventGridService push.
