# PragyaAI-V2 Domain Model

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Domain Boundaries](#domain-boundaries)
- [Data Source Model](#data-source-model)
- [Business Rules](#business-rules)
- [Domain Diagram](#domain-diagram)
- [Cross References](#cross-references)

---

## Purpose

The Domain Model defines the business concepts that govern Data Source
Management and future enterprise knowledge capabilities.

## Domain Boundaries

The Domain layer contains:

- Entities
- Enums
- Value Objects
- Aggregates
- Business Rules

The Domain layer does not contain:

- EF Core
- SQL
- HTTP
- UI
- Framework-specific infrastructure

## Data Source Model

### Aggregate

- `DataSource`

### Enums

- `DataSourceType`
- `AuthenticationType`

### Entity Responsibilities

The `DataSource` aggregate represents a registered enterprise system.
It holds the business identity and validated configuration needed by the
application to manage that system.

## Business Rules

- Data Source name is required.
- Data Source type must be known and valid.
- Authentication type must be known and valid.
- Identity must be present and non-empty.
- Optional values are normalized before use.
- Business rules remain inside the Domain layer.

## Domain Diagram

```plantuml
@startuml
class DataSource {
  +Guid Id
  +string Name
  +DataSourceType Type
  +AuthenticationType AuthenticationType
  +string? ConnectionString
  +string? Description
}

enum DataSourceType
enum AuthenticationType

DataSource --> DataSourceType
DataSource --> AuthenticationType
@enduml
```

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Connector Architecture](ConnectorArchitecture.md)
- [Security Architecture](SecurityArchitecture.md)
- [Feature 001 - Data Source Management](../FeatureSpecifications/Feature-001-DataSourceManagement.md)
- [Glossary](../../.ai/glossary.md)

