# PragyaAI-V2 Connector Architecture

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Connector Principles](#connector-principles)
- [Contracts](#contracts)
- [Extensibility Model](#extensibility-model)
- [Connector Flow](#connector-flow)
- [Cross References](#cross-references)

---

## Purpose

The connector architecture defines how PragyaAI communicates with enterprise
systems without coupling the core application to any specific technology.

## Connector Principles

- Every enterprise system is accessed through `IDataSourceConnector`.
- The Application layer depends only on connector abstractions.
- Connector implementations are replaceable and pluggable.
- New connectors should not require changes to the core Application design.

## Contracts

- `IDataSourceConnector`
- `IDataSourceConnectorFactory`
- `IDataSourceRepository`

These contracts support selection, creation, and persistence of connector-
related data source information without exposing infrastructure details to
Application.

## Extensibility Model

The connector strategy allows new enterprise systems to be introduced by
adding new implementations rather than changing core workflows.

Supported future connector categories include:

- SQL Server
- Oracle
- PostgreSQL
- MySQL
- REST APIs
- SharePoint
- SAP
- Salesforce
- CSV and Excel
- PDF
- Cloud storage sources

## Connector Flow

```plantuml
@startuml
actor "Application Workflow" as App
rectangle "IDataSourceConnectorFactory" as Factory
rectangle "IDataSourceConnector" as Connector
rectangle "Enterprise System" as System

App --> Factory : Create(provider)
Factory --> Connector : resolve implementation
App --> Connector : CanConnectAsync()
Connector --> System : connect / validate
System --> Connector : result
Connector --> App : success / failure
@enduml
```

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Domain Model](DomainModel.md)
- [Persistence Architecture](PersistenceArchitecture.md)
- [Feature 001 - Data Source Management](../FeatureSpecifications/Feature-001-DataSourceManagement.md)
- [Feature 002 - Connector Framework](../FeatureSpecifications/Feature-002-ConnectorFramework.md)
- [Glossary](../../.ai/glossary.md)

