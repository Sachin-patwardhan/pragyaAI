# PragyaAI-V2 Coding Standards

Version: 1.0

Status: Approved

Owner: Chief Software Architect

---

# Purpose

This document defines the coding standards for PragyaAI-V2.

Every contributor, including AI coding assistants (Codex, ChatGPT), must follow these standards.

The goals are:

- Readable code
- Maintainable code
- Testable code
- Secure code
- Consistent code
- Enterprise-quality software

---

# General Principles

Always write code that is:

- Simple
- Readable
- Maintainable
- Testable
- Extensible

Prefer clarity over cleverness.

Code is written once but read many times.

---

# Architecture Rules

Always follow:

- SOLID
- Clean Architecture
- Domain Driven Design
- CQRS
- Vertical Slice Architecture
- Dependency Injection

Never violate layer boundaries.

---

# Naming Conventions

## Projects

PragyaAI.Domain

PragyaAI.Application

PragyaAI.Persistence

PragyaAI.SharedKernel

PragyaAI.Web

---

## Classes

PascalCase

Examples

DataSource

RegisterDataSourceCommand

MetadataDiscoveryService

---

## Interfaces

Prefix with I

Examples

IDataSourceRepository

IDataSourceConnector

IAIProvider

---

## Methods

PascalCase

Examples

Register()

Validate()

TestConnectionAsync()

---

## Properties

PascalCase

Examples

Name

Description

CreatedOn

---

## Fields

Private fields begin with underscore

Example

\_privateRepository

---

## Constants

PascalCase

Example

DefaultTimeout

---

## Variables

camelCase

Example

connectionString

repository

---

# File Organization

One public type per file.

File name must match class name.

Example

DataSource.cs

IDataSourceRepository.cs

---

# Namespaces

Use file-scoped namespaces.

Example

namespace PragyaAI.Domain.Entities;

---

# Nullable Reference Types

Always enabled.

Never disable nullable analysis.

Avoid null wherever possible.

---

# Async Programming

Use async/await.

Methods returning asynchronous results must end with Async.

Example

GetByIdAsync()

SaveChangesAsync()

---

# Dependency Injection

Always use constructor injection.

Never use Service Locator.

Never instantiate services directly using new inside business logic.

---

# Exception Handling

Do not use exceptions for normal business flow.

Prefer Result<T> or equivalent domain/application result types.

Catch only exceptions you can handle meaningfully.

Never swallow exceptions silently.

Always log unexpected exceptions appropriately.

---

# Domain Layer Rules

Domain contains:

- Entities
- Value Objects
- Enums
- Business Rules

Domain must NOT contain:

- EF Core
- SQL
- HTTP
- Logging
- UI
- Framework dependencies

---

# Application Layer Rules

Application contains:

- Commands
- Queries
- Handlers
- Validators
- DTOs
- Interfaces

Application must not access databases directly.

Application communicates only through abstractions.

---

# Persistence Rules

Persistence contains:

- DbContext
- Repositories
- Entity Configurations
- Migrations

No business rules belong here.

Use Fluent API instead of data annotations where practical.

---

# Presentation Rules

Presentation contains:

- Pages
- Components
- Navigation
- View models

Business logic belongs in the Application layer, not the UI.

---

# Connector Rules

Enterprise systems must be accessed through:

IDataSourceConnector

Never access SQL Server directly from:

- Blazor
- Application handlers
- AI services

Support future connectors without architectural changes.

---

# Method Size

Target:

20–40 lines

Maximum guideline:

100 lines

If longer, consider extracting responsibilities.

---

# Class Size

Target:

100–200 lines

If larger, evaluate whether multiple responsibilities have accumulated.

---

# Method Responsibilities

Each method should perform one logical task.

Avoid deeply nested code.

Prefer early returns.

---

# Comments

Write self-explanatory code.

Comments should explain _why_, not _what_.

Avoid redundant comments.

Bad

// increment i

i++;

Good

// Retry after transient SQL timeout

---

# Logging

Log:

- Errors
- Warnings
- Significant business events

Never log:

- Passwords
- Secrets
- Connection strings
- Tokens

---

# Security

Never store passwords in plain text.

Encrypt sensitive information before persistence.

Use secure secret management.

Validate all external input.

Avoid SQL injection by using parameterized queries or ORM facilities.

---

# Performance

Prefer asynchronous APIs.

Avoid unnecessary database round trips.

Avoid loading more data than required.

Measure performance before optimizing.

---

# Testing

Every business rule should be testable.

Write unit tests for:

- Domain logic
- Validators
- Command handlers

Avoid testing framework internals.

---

# Git Standards

One logical change per commit.

Use Conventional Commits.

Examples

feat(domain): add DataSource entity

feat(application): add register data source command

fix(persistence): resolve migration issue

docs: update architecture decisions

refactor(domain): simplify validation logic

---

# Code Review Checklist

Before committing:

- Solution builds successfully
- No compiler errors
- No unnecessary warnings
- Naming is consistent
- Architecture respected
- No duplicate code
- No dead code
- No commented-out code
- No hardcoded secrets
- Files are in correct layers

---

# AI Coding Rules

Codex must:

- Modify only requested files
- Stop after completing the assigned task
- Explain implementation decisions
- Verify build
- Suggest commit message

Codex must NOT:

- Redesign architecture
- Add unnecessary packages
- Modify unrelated files
- Generate placeholder implementations
- Continue beyond the assigned milestone

---

# Definition of Quality

Every contribution should be:

- Correct
- Readable
- Maintainable
- Secure
- Testable
- Extensible
- Production-ready

Enterprise quality always takes precedence over development speed.
