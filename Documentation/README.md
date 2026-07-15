# EDDY.IS.EmailMarketingIntegrator — Enterprise Documentation

Reverse-engineered documentation for the Email Marketing Integrator solution. Prepared for engineering teams maintaining, extending, or rewriting the application.

## Solution Analyzed

| Project | Status |
|---------|--------|
| EDDY.IS.EmailMarketingIntegrator.API | Complete |
| EDDY.IS.EmailMarketingIntegrator.Core | Complete |
| EDDY.IS.EmailMarketingIntegrator.Data | Complete |
| EDDY.IS.EmailMarketingIntegrator.Test | Complete |

**Total:** 4 projects, ~180 source files, 17 API endpoints, 17 services, 8 repositories, 1 DbContext.

---

## Documentation Map

| Section | Document |
|---------|----------|
| **1. Executive Summary** | [ExecutiveSummary.md](./ExecutiveSummary.md) |
| **2–3. Solution & Architecture** | [Architecture.md](./Architecture.md) |
| **4. Projects** | [Projects/](./Projects/) |
| **5. Folders** | Covered within project docs |
| **6. Classes** | [Diagrams/KeyClasses.md](./Diagrams/KeyClasses.md) |
| **7. Business Logic** | [BusinessProcesses.md](./BusinessProcesses.md) |
| **8. API** | [APIs/](./APIs/) |
| **9. Database** | [Database/DatabaseOverview.md](./Database/DatabaseOverview.md) |
| **10. Entities** | [Entities/EntitiesIndex.md](./Entities/EntitiesIndex.md) |
| **11. Services** | [Services/ServicesIndex.md](./Services/ServicesIndex.md) |
| **12. Dependency Injection** | [Diagrams/DependencyInjection.md](./Diagrams/DependencyInjection.md) |
| **13. Configuration** | [Deployment/Configuration.md](./Deployment/Configuration.md) |
| **14. Authentication** | [Security/Authentication.md](./Security/Authentication.md) |
| **15. Background Processing** | None — documented in Architecture.md |
| **16. Integrations** | [Diagrams/Integrations.md](./Diagrams/Integrations.md) |
| **17. Logging** | [Diagrams/Logging.md](./Diagrams/Logging.md) |
| **18. Exception Handling** | [Diagrams/ExceptionHandling.md](./Diagrams/ExceptionHandling.md) |
| **19. Security Review** | [Security/SecurityReview.md](./Security/SecurityReview.md) |
| **20. Performance** | [Performance/PerformanceReview.md](./Performance/PerformanceReview.md) |
| **21. Code Quality** | [Diagrams/CodeQuality.md](./Diagrams/CodeQuality.md) |
| **22. Design Patterns** | [Diagrams/DesignPatterns.md](./Diagrams/DesignPatterns.md) |
| **23. Testing** | [Diagrams/Testing.md](./Diagrams/Testing.md) |
| **24. Deployment** | [Deployment/DeploymentOverview.md](./Deployment/DeploymentOverview.md) |
| **25. Data Flow** | [Diagrams/Workflows.md](./Diagrams/Workflows.md) |
| **26–29. Diagrams** | [Diagrams/](./Diagrams/) |
| **30. Refactoring** | [Refactoring/Recommendations.md](./Refactoring/Recommendations.md) |
| **31. AI Knowledge Base** | [AI_CONTEXT.md](./AI_CONTEXT.md) |

---

## Quick Start for New Engineers

1. Read [ExecutiveSummary.md](./ExecutiveSummary.md) (10 min)
2. Read [AI_CONTEXT.md](./AI_CONTEXT.md) (5 min)
3. Trace one workflow in [BusinessProcesses.md](./BusinessProcesses.md) Process 1
4. Review [Diagrams/Workflows.md](./Diagrams/Workflows.md) sequence diagrams
5. Check [Refactoring/Recommendations.md](./Refactoring/Recommendations.md) before making changes

---

## Key Findings

- **Event-driven** integration between EMS and ActiveCampaign via Azure Event Grid
- **No authentication** — critical security gap
- **Two parallel pipelines** — legacy and refactored
- **Secrets in source control** — must rotate and externalize
- **Sync-over-async** — primary performance concern
- **Good unit test coverage** for core services; no integration tests

---

## Uncertainty Notes

| Topic | Confidence | Reason |
|-------|------------|--------|
| Production deployment config | Low | Not in repo |
| Event Grid subscription mappings | Low | Configured in Azure, not code |
| SQL view definitions | Low | Views referenced but not defined in repo |
| Legacy pipeline deprecation status | Medium | No comments indicating retirement |
| Nexus connection purpose | High (unused) | Grep confirms no references |

---

## Folder Structure

```
Documentation/
├── README.md                    (this file)
├── ExecutiveSummary.md
├── Architecture.md
├── BusinessProcesses.md
├── AI_CONTEXT.md
├── APIs/
│   ├── README.md
│   ├── ExternalCorrespondents.md
│   └── RemainingEndpoints.md
├── Database/
│   └── DatabaseOverview.md
├── Entities/
│   └── EntitiesIndex.md
├── Services/
│   └── ServicesIndex.md
├── Projects/
│   ├── API.md
│   ├── Core.md
│   ├── Data.md
│   └── Test.md
├── Security/
│   ├── Authentication.md
│   └── SecurityReview.md
├── Performance/
│   └── PerformanceReview.md
├── Deployment/
│   ├── DeploymentOverview.md
│   └── Configuration.md
├── Diagrams/
│   ├── Workflows.md
│   ├── DesignPatterns.md
│   ├── Integrations.md
│   ├── Logging.md
│   ├── ExceptionHandling.md
│   ├── DependencyInjection.md
│   ├── CodeQuality.md
│   ├── Testing.md
│   └── KeyClasses.md
└── Refactoring/
    └── Recommendations.md
```
