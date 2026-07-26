# PragyaAI-V2 Testing Strategy

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Testing Principles](#testing-principles)
- [Test Coverage Priorities](#test-coverage-priorities)
- [Execution Strategy](#execution-strategy)
- [Cross References](#cross-references)

---

## Purpose

This document defines the testing approach for PragyaAI-V2.
The goal is to keep the platform testable, reliable, and safe to evolve.

## Testing Principles

- Test business rules in the Domain layer.
- Test workflows and validations in the Application layer.
- Keep infrastructure tests focused and purposeful.
- Avoid testing framework internals.
- Prefer deterministic tests with clear assertions.

## Test Coverage Priorities

1. Domain logic
2. Application handlers and validators
3. Critical persistence mappings and repository behavior
4. Security-sensitive paths
5. Integration boundaries for connectors when introduced

## Execution Strategy

- Run unit tests on every significant change.
- Run integration tests when persistence or external boundaries change.
- Verify builds before review and handoff.
- Add tests for new business rules and regressions.

## Cross References

- [Definition of Ready](DefinitionOfReady.md)
- [Definition of Done](DefinitionOfDone.md)
- [Coding Standards](../.ai/coding-standards.md)
- [Feature 001 - Data Source Management](FeatureSpecifications/Feature-001-DataSourceManagement.md)

