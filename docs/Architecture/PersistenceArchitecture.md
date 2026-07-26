# PragyaAI-V2 Persistence Architecture

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Persistence Responsibilities](#persistence-responsibilities)
- [EF Core Usage](#ef-core-usage)
- [Repository Model](#repository-model)
- [Persistence Diagram](#persistence-diagram)
- [Cross References](#cross-references)

---

## Purpose

The Persistence architecture defines how PragyaAI stores and retrieves data
while preserving the Clean Architecture boundary.

## Persistence Responsibilities

- DbContext management
- Entity configuration
- Repository implementations
- Database migrations
- Database access coordination

## EF Core Usage

EF Core is restricted to the Persistence layer.

It is used for:

- Mapping domain entities to tables
- CRUD operations
- Migrations
- Query execution where appropriate

## Repository Model

- Application defines repository interfaces.
- Persistence implements those interfaces.
- Application never references EF Core directly.
- Domain never references persistence concerns.

## Persistence Diagram

```plantuml
@startuml
package "Application" {
  interface IDataSourceRepository
}

package "Persistence" {
  class PragyaDbContext
  class DataSourceRepository
  class DataSourceConfiguration
}

package "Domain" {
  class DataSource
}

IDataSourceRepository <|.. DataSourceRepository
DataSourceRepository --> PragyaDbContext
PragyaDbContext --> DataSource
DataSourceConfiguration ..> DataSource
@enduml
```

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Domain Model](DomainModel.md)
- [Connector Architecture](ConnectorArchitecture.md)
- [Definition of Done](../../docs/DefinitionOfDone.md)
- [Feature 001 - Data Source Management](../FeatureSpecifications/Feature-001-DataSourceManagement.md)

