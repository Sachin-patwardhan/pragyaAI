# PragyaAI-V2 Git Workflow

This document defines the approved Git workflow for PragyaAI-V2.

## Purpose

The workflow keeps the repository stable, traceable, and suitable for enterprise development.

## Branch Strategy

- `main` is the integration branch for approved changes.
- Work should be performed on feature branches.
- Each branch should represent one logical unit of work.

## Branch Naming

Use a consistent prefix-based naming convention.

Examples:

- `feature/001-data-source-management`
- `feature/002-connector-framework`
- `docs/feature-specs`
- `fix/persistence-migration`

## Commit Standards

Use [Conventional Commits](https://www.conventionalcommits.org/).

Examples:

- `feat(domain): add data source entity`
- `feat(application): add data source contracts`
- `docs: add connector framework specification`
- `fix(persistence): align migration snapshot`

## Recommended Workflow

1. Read the relevant project documentation.
2. Confirm the milestone or task scope.
3. Implement only the approved change.
4. Verify the solution builds successfully.
5. Review the change for architecture and terminology compliance.
6. Commit with a Conventional Commit message.
7. Push the branch for review.

## Review Expectations

- No unrelated changes.
- No architectural drift.
- No unnecessary dependencies.
- No secret material in Git.
- No incomplete placeholder work.

## Cross References

- [Project Context](../.ai/project-context.md)
- [Coding Standards](../.ai/coding-standards.md)
- [Definition of Done](DefinitionOfDone.md)

