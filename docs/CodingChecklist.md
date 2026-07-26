# PragyaAI-V2 Coding Checklist

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Checklist](#checklist)
- [Review Notes](#review-notes)
- [Cross References](#cross-references)

---

## Purpose

Use this checklist before committing any change to PragyaAI-V2.
The checklist is intended to protect architecture, readability, maintainability,
and security.

## Checklist

- [ ] Solution builds successfully
- [ ] No unrelated files modified
- [ ] Layer boundaries respected
- [ ] File-scoped namespaces used
- [ ] Nullable reference types enabled
- [ ] No unnecessary packages added
- [ ] No hardcoded secrets or connection strings
- [ ] Naming follows the glossary and coding standards
- [ ] Business rules remain in the correct layer
- [ ] Code is readable and maintainable
- [ ] Validation and security implications reviewed
- [ ] Documentation updated when required
- [ ] Conventional Commit message prepared

## Review Notes

- Prefer small, focused changes.
- Avoid duplicate logic and dead code.
- Keep classes and methods within the recommended size guidelines.
- If a change affects multiple layers, confirm the scope before proceeding.

## Cross References

- [Coding Standards](../.ai/coding-standards.md)
- [Definition of Done](DefinitionOfDone.md)
- [Git Workflow](GitWorkflow.md)
- [Security Guidelines](SecurityGuidelines.md)

