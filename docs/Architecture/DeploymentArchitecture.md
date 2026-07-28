# PragyaAI-V2 Deployment Architecture

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Deployment Principles](#deployment-principles)
- [Target Environments](#target-environments)
- [Operational Boundaries](#operational-boundaries)
- [Cross References](#cross-references)

---

## Purpose

The Deployment architecture describes how PragyaAI is packaged and operated
in environments that support enterprise delivery.

## Deployment Principles

- Preserve clean separation of concerns.
- Keep infrastructure concerns outside business layers.
- Support configuration through approved environment mechanisms.
- Avoid environment-specific assumptions in core application code.

## Target Environments

- Development
- Test
- UAT
- Production

## Operational Boundaries

- Configuration must be externalized.
- Secrets must not be committed to Git.
- Database access must remain inside Persistence.
- UI, Application, Domain, and Persistence must remain deployable as a unit.

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Security Architecture](SecurityArchitecture.md)
- [Release Strategy](../../docs/ReleaseStrategy.md)
- [Project Context](../../.ai/project-context.md)

