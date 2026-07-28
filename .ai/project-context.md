# PragyaAI-V2 Project Context

Version: 1.0

Status: Active

Owner: Product Owner / Chief Software Architect

---

# Project Name

PragyaAI-V2

---

# Tagline

Transforming Enterprise Data into Business Wisdom

---

# Vision

PragyaAI is an Enterprise Knowledge Intelligence Platform (EKIP).

It enables organizations to transform disconnected enterprise systems into a unified knowledge platform that can be explored, searched and queried using Natural Language.

PragyaAI is NOT another AI chatbot.

It is an Enterprise Intelligence Platform.

---

# Mission

Enable every organization to interact with its enterprise knowledge using AI while maintaining security, governance and extensibility.

---

# Long-Term Goals

PragyaAI will become a platform capable of:

- Connecting to enterprise systems
- Understanding enterprise metadata
- Building enterprise knowledge
- Creating semantic relationships
- Supporting AI-powered conversations
- Assisting decision makers
- Acting as an Enterprise AI Copilot

---

# Core Principles

PragyaAI must always be:

- Secure
- Modular
- Extensible
- Enterprise Ready
- AI First
- Cloud Ready
- Maintainable
- Testable

---

# Product Philosophy

Business users should never need SQL.

Business users should never understand database schemas.

PragyaAI converts technical information into business knowledge.

---

# Enterprise Systems

Current

- SQL Server

Planned

- Oracle
- PostgreSQL
- MySQL
- SQLite
- SAP
- SharePoint
- Salesforce
- REST APIs
- GraphQL
- CSV
- Excel
- PDF
- Azure Storage
- AWS S3
- MongoDB
- Snowflake

Adding a new enterprise system should require only a new connector implementation.

The core application must remain unchanged.

---

# Architecture

The solution follows:

- Clean Architecture
- Domain Driven Design
- CQRS
- Vertical Slice Architecture
- SOLID
- Dependency Injection

---

# Layer Responsibilities

## Domain

Contains:

- Entities
- Value Objects
- Aggregates
- Business Rules
- Domain Services

Never contains:

- EF Core
- SQL
- HTTP
- Logging
- UI
- Infrastructure

---

## Application

Contains:

- Commands
- Queries
- Handlers
- Validators
- Interfaces
- DTOs
- Business Workflows

No infrastructure code.

---

## Persistence

Contains:

- DbContext
- Repository Implementations
- Entity Configurations
- Migrations
- Database Access

No business logic.

---

## Presentation

Contains:

- Blazor Pages
- Components
- Navigation
- View Models

Business logic belongs in Application.

---

# Connector Architecture

Every enterprise system is accessed through:

IDataSourceConnector

No layer may directly communicate with SQL Server or any other enterprise system.

Future connectors must be plug-and-play.

---

# AI Architecture

The AI layer is independent from business logic.

Supported providers:

Current

- OpenAI

Future

- Azure OpenAI
- Claude
- Gemini
- Ollama
- Local Models

Business logic must never depend on a specific LLM provider.

---

# Knowledge Flow

Enterprise System

↓

Connector

↓

Metadata Discovery

↓

Knowledge Engine

↓

Semantic Layer

↓

AI Engine

↓

Business User

---

# Security Principles

Passwords are never stored in plain text.

Secrets are never committed to Git.

Connection strings are generated, not manually maintained.

Sensitive information must be encrypted.

Authentication and authorization are mandatory.

---

# Coding Principles

Always follow:

- SOLID
- KISS
- YAGNI
- DRY

Prefer readability over cleverness.

Prefer composition over inheritance.

Write production-ready code.

---

# Development Workflow

Every feature follows:

Business Analysis

↓

Architecture

↓

Feature Specification

↓

Codex Implementation

↓

Build

↓

Architecture Review

↓

Git Commit

↓

Git Push

↓

Sprint Update

Never skip any step.

---

# AI Responsibilities

## ChatGPT

Responsible for:

- Product Vision
- Enterprise Architecture
- Sprint Planning
- Feature Specifications
- Code Reviews
- Architecture Reviews
- Design Decisions

ChatGPT does NOT own implementation.

---

## Codex

Responsible for:

- Production code
- Refactoring
- Unit Tests
- Build verification

Codex must never redesign architecture.

---

# Current Sprint

Sprint 1

Goal

Enterprise Data Source Management

Current Feature

Feature-001

Data Source Management

Current Milestone

Milestone M1

Domain Model

---

# Current Development Status

Completed

- Repository Structure
- Solution Setup
- AI Governance
- Coding Standards
- Technology Stack
- Glossary
- Architecture Framework

In Progress

- Feature-001
- Sprint-1

Pending

- Connector Framework
- Metadata Discovery
- Knowledge Engine
- AI Gateway
- Enterprise Chat
- Enterprise Search
- Administration
- Security
- Monitoring

---

# Success Criteria

PragyaAI succeeds when:

- Enterprise systems connect through standard connectors.
- Metadata is transformed into business knowledge.
- Business users interact using natural language.
- The architecture remains extensible.
- New connectors can be added without modifying the core application.
- AI providers can be replaced without changing business logic.

---

# AI Instructions

Always read this document before making architectural or implementation decisions.

When in doubt:

1. Preserve architecture.
2. Preserve extensibility.
3. Preserve security.
4. Preserve maintainability.

Never optimize for short-term speed at the expense of long-term architecture.

This document is the single source of truth for the PragyaAI-V2 project.