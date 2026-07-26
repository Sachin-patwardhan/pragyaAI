# PragyaAI-V2 Repository Structure

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [Repository Layout](#repository-layout)
- [Layer Overview](#layer-overview)
- [Cross References](#cross-references)

---

## Purpose

This document describes the approved repository layout for PragyaAI-V2.
The structure supports Clean Architecture, DDD, and feature-oriented delivery.

## Repository Layout

```text
PragyaAI-V2
├── .ai
├── docs
├── database
├── scripts
├── src
│   ├── Core
│   │   ├── PragyaAI.SharedKernel
│   │   ├── PragyaAI.Domain
│   │   ├── PragyaAI.Application
│   │   └── PragyaAI.Persistence
│   └── Presentation
│       └── PragyaAI.Web
└── tests
```

## Layer Overview

- `.ai` contains governance, prompts, and AI working guidance.
- `docs` contains product, engineering, and feature documentation.
- `src/Core` contains the core architecture layers.
- `src/Presentation` contains the user-facing application.
- `tests` contains automated tests.
- `database` stores database-related artifacts when required.
- `scripts` stores automation and operational scripts.

## Cross References

- [Project Context](../.ai/project-context.md)
- [Coding Standards](../.ai/coding-standards.md)
- [Documentation README](README.md)
- [Product Backlog](ProductBacklog.md)

