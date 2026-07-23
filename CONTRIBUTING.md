# Contributing to PragyaAI-V2

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Before You Start](#before-you-start)
- [Workflow](#workflow)
- [Coding and Documentation Standards](#coding-and-documentation-standards)
- [Commit Standards](#commit-standards)
- [Review Expectations](#review-expectations)

---

## Purpose

This document defines how contributors should work in PragyaAI-V2.
The goal is to keep the repository enterprise-ready, consistent, and aligned
with the approved architecture.

## Before You Start

Read the following documents before making changes:

- [.ai/project-context.md](.ai/project-context.md)
- [.ai/architect-system-prompt.md](.ai/architect-system-prompt.md)
- [.ai/codex-system-prompt.md](.ai/codex-system-prompt.md)
- [.ai/coding-standards.md](.ai/coding-standards.md)
- [.ai/tech-stack.md](.ai/tech-stack.md)
- [.ai/glossary.md](.ai/glossary.md)
- [docs/README.md](docs/README.md)
- [docs/GitWorkflow.md](docs/GitWorkflow.md)

## Workflow

1. Confirm the approved feature or milestone.
2. Identify the exact files that will change.
3. Implement only the requested scope.
4. Verify the solution builds successfully.
5. Review the change for architecture, security, and terminology compliance.
6. Commit using a Conventional Commit message.
7. Push the branch for review.

## Coding and Documentation Standards

- Follow Clean Architecture, DDD, CQRS, and Vertical Slice Architecture.
- Respect layer boundaries.
- Use file-scoped namespaces and nullable reference types.
- Do not introduce unnecessary dependencies.
- Do not modify unrelated files.
- Keep documentation consistent with the glossary and feature specifications.

## Commit Standards

Use [Conventional Commits](https://www.conventionalcommits.org/).

Examples:

- `feat(domain): add data source entity`
- `docs: add repository governance documents`
- `fix(persistence): align migration snapshot`

## Review Expectations

- Solution builds successfully.
- Changes are scoped to the approved work.
- Documentation remains consistent with the project vocabulary.
- No secrets, credentials, or connection strings are committed.

