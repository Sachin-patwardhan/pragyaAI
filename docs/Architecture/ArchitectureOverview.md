# PragyaAI-V2 Architecture Overview

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Architecture Principles](#architecture-principles)
- [Layered Architecture](#layered-architecture)
- [Core Design Decisions](#core-design-decisions)
- [Architecture Diagram](#architecture-diagram)
- [Cross References](#cross-references)

---

## Purpose

PragyaAI-V2 is an Enterprise Knowledge Intelligence Platform (EKIP) that
connects to enterprise systems, discovers metadata, builds business knowledge,
and enables governed natural-language experiences.

This document provides the high-level architectural view of the solution.

## Architecture Principles

- Clean Architecture
- Domain Driven Design
- CQRS
- Vertical Slice Architecture
- SOLID
- Dependency Injection
- Open Closed Principle
- Enterprise connector abstraction

## Layered Architecture

- `PragyaAI.Domain` contains entities, enums, value objects, aggregates, and business rules.
- `PragyaAI.Application` contains commands, queries, handlers, validators, and interfaces.
- `PragyaAI.Persistence` contains EF Core, repository implementations, configurations, and migrations.
- `PragyaAI.Web` contains the Blazor Server presentation layer.
- `PragyaAI.SharedKernel` contains shared primitives used across layers.

## Core Design Decisions

- Enterprise systems are accessed only through `IDataSourceConnector`.
- Application depends on abstractions, not infrastructure details.
- Persistence owns database access and EF Core configuration.
- Domain contains business rules and remains framework independent.
- AI services remain provider-independent and replaceable.

## Architecture Diagram

```plantuml
@startuml
skinparam componentStyle rectangle

package "Presentation" {
  [PragyaAI.Web]
}

package "Application" {
  [Commands]
  [Queries]
  [Handlers]
  [Contracts]
}

package "Domain" {
  [Entities]
  [Enums]
  [Business Rules]
}

package "Persistence" {
  [DbContext]
  [Repositories]
  [Configurations]
  [Migrations]
}

package "External Systems" {
  [SQL Server]
  [Oracle]
  [REST APIs]
  [SharePoint]
}

[PragyaAI.Web] --> [Handlers]
[Handlers] --> [Contracts]
[Contracts] --> [Repositories]
[Repositories] --> [DbContext]
[DbContext] --> [Entities]
[Entities] --> [Business Rules]
[Repositories] --> [SQL Server]
[Repositories] --> [Oracle]
[Repositories] --> [REST APIs]
[Repositories] --> [SharePoint]
@enduml
```

## Cross References

- [Domain Model](DomainModel.md)
- [Connector Architecture](ConnectorArchitecture.md)
- [Persistence Architecture](PersistenceArchitecture.md)
- [Presentation Architecture](PresentationArchitecture.md)
- [Security Architecture](SecurityArchitecture.md)
- [Deployment Architecture](DeploymentArchitecture.md)
- [AI Architecture](AIArchitecture.md)
- [Project Context](../../.ai/project-context.md)
- [Glossary](../../.ai/glossary.md)

