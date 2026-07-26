# PragyaAI-V2 Presentation Architecture

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Presentation Responsibilities](#presentation-responsibilities)
- [Blazor Server Boundary](#blazor-server-boundary)
- [Interaction Flow](#interaction-flow)
- [Cross References](#cross-references)

---

## Purpose

The Presentation architecture defines how users interact with PragyaAI through
the approved web front end without embedding business logic in the UI.

## Presentation Responsibilities

- Render pages and components
- Collect user input
- Trigger Application layer workflows
- Present results and validation feedback

## Blazor Server Boundary

The Presentation layer must not:

- Access databases directly
- Implement business rules
- Depend on specific connector implementations
- Circumvent Application layer contracts

## Interaction Flow

```plantuml
@startuml
actor User
rectangle "Blazor Server UI" as UI
rectangle "Application Handlers" as App
rectangle "Persistence" as Persistence

User --> UI : interact
UI --> App : command/query
App --> Persistence : through abstractions
Persistence --> App : result
App --> UI : response
UI --> User : render
@enduml
```

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Application layer guidance](../../.ai/project-context.md)
- [Git Workflow](../../docs/GitWorkflow.md)
- [Feature 001 - Data Source Management](../FeatureSpecifications/Feature-001-DataSourceManagement.md)

