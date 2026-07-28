# Security Policy

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Security Principles](#security-principles)
- [Sensitive Data Rules](#sensitive-data-rules)
- [Reporting Security Issues](#reporting-security-issues)
- [Related Documents](#related-documents)

---

## Purpose

This document defines the security expectations for PragyaAI-V2 repository
contributions and documentation.

## Security Principles

- Never store passwords in plain text.
- Never commit secrets to Git.
- Never expose connection strings in logs or documentation.
- Encrypt sensitive information before persistence.
- Validate all external input.
- Apply authentication and authorization consistently.

## Sensitive Data Rules

Contributors must not include:

- Passwords
- API keys
- Access tokens
- Connection strings
- Private certificates
- Production configuration secrets

If a security-related example is required, use sanitized placeholder data only.

## Reporting Security Issues

If a security issue is discovered:

1. Stop any further public disclosure.
2. Document the issue privately.
3. Notify the project owner or maintainer.
4. Wait for an approved remediation path before publishing details.

## Related Documents

- [Project Context](.ai/project-context.md)
- [Coding Standards](.ai/coding-standards.md)
- [Technology Stack](.ai/tech-stack.md)
- [Feature 001 - Data Source Management](docs/FeatureSpecifications/Feature-001-DataSourceManagement.md)

