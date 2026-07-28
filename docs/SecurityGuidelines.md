# PragyaAI-V2 Security Guidelines

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Security Principles](#security-principles)
- [Data Protection](#data-protection)
- [Operational Safety](#operational-safety)
- [Cross References](#cross-references)

---

## Purpose

This document defines the baseline security guidelines for PragyaAI-V2.
Security is a core product requirement and must be considered in every change.

## Security Principles

- Never store passwords in plain text.
- Never commit secrets to Git.
- Never log connection strings, tokens, or credentials.
- Validate all external input.
- Enforce authentication and authorization where applicable.
- Keep security-sensitive logic out of the presentation layer.

## Data Protection

- Use encrypted storage for sensitive information when persisted.
- Prefer secure secret management for development and production.
- Minimize exposure of confidential enterprise metadata.
- Treat connection information as sensitive by default.

## Operational Safety

- Review security implications before releasing changes.
- Escalate unclear credential, encryption, or authorization decisions.
- Add security tests where a change touches sensitive paths.
- Keep auditability in mind for administrative actions.

## Cross References

- [Project Context](../.ai/project-context.md)
- [Coding Standards](../.ai/coding-standards.md)
- [Technology Stack](../.ai/tech-stack.md)
- [Feature 001 - Data Source Management](FeatureSpecifications/Feature-001-DataSourceManagement.md)

