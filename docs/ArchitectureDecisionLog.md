# Architecture Decision Log (ADR)

## ADR-001

Title:
Enterprise Connector Abstraction

Status:
Accepted

Decision:
All enterprise systems shall be accessed only through IDataSourceConnector.

Reason:
Supports future connectors without changing the Application layer.

---

## ADR-002

Title:
Clean Architecture

Status:
Accepted

Decision:
Business logic belongs only in the Domain layer.

---

## ADR-003

Title:
CQRS

Status:
Accepted

Decision:
Commands and Queries are implemented separately.

---

## ADR-004

Title:
Persistence Isolation

Status:
Accepted

Decision:
EF Core is restricted to the Persistence project.

---

## ADR-005

Title:
AI Independence

Status:
Accepted

Decision:
AI services communicate through abstractions and remain replaceable.
