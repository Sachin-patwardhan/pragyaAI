# PragyaAI-V2 Technology Stack

Version: 1.0

Status: Approved

Owner: Chief Software Architect

---

# Purpose

This document defines the approved technology stack for PragyaAI-V2.

Every technology selection must support the following goals:

- Enterprise readiness
- Long-term maintainability
- Extensibility
- Performance
- Security
- Cloud readiness
- AI integration

Technology changes require an Architecture Decision Record (ADR).

---

# Solution Overview

PragyaAI is built using a hybrid architecture.

.NET is responsible for:

- Enterprise Platform
- Business Logic
- Security
- Administration
- Connectors
- Metadata Management
- APIs
- User Interface

Python is responsible for:

- AI Orchestration
- Agentic Workflows
- RAG
- Embeddings
- LLM Integrations
- Semantic Processing

---

# Development Environment

## IDE

Primary

- Visual Studio Code

Secondary

- Visual Studio 2026 (Debugging & Profiling)

Reason

VS Code provides the best AI-assisted development experience while Visual Studio remains valuable for diagnostics.

---

# Source Control

Git

Repository

GitHub

Branch Strategy

Git Feature Branch Workflow

Commit Style

Conventional Commits

---

# Programming Languages

Primary

C#

Version

.NET 10

Secondary

Python 3.12+

Reason

C# for enterprise application development.

Python for AI ecosystem.

---

# .NET Platform

Framework

ASP.NET Core

Version

.NET 10

Reason

Enterprise-grade platform with long-term support.

---

# User Interface

Framework

Blazor Server

Reason

- Single technology stack
- Native .NET
- Enterprise applications
- Easy deployment
- Excellent integration

Future

Blazor WebAssembly (optional)

---

# Application Architecture

- Clean Architecture
- Domain Driven Design
- CQRS
- Vertical Slice Architecture

Reason

Maintainability and scalability.

---

# Dependency Injection

Built-in Microsoft Dependency Injection

Reason

Simple

Reliable

Well supported

---

# ORM

Primary

Entity Framework Core

Purpose

CRUD

Migrations

Mapping

Secondary

Dapper

Purpose

High-performance read queries

Complex reporting

Bulk operations

---

# Database

Current

SQL Server

Future

Oracle

PostgreSQL

MySQL

SQLite

Snowflake

MongoDB

Reason

Connector-based architecture.

---

# Database Access

Application Layer

↓

Repository Interfaces

↓

Persistence

↓

EF Core / Dapper

↓

Database

No direct database access from UI.

---

# Authentication

Current

ASP.NET Identity

Future

Azure AD

OAuth2

OpenID Connect

SAML

---

# Authorization

Role-Based Access Control (RBAC)

Future

Policy-Based Authorization

Claims-Based Authorization

---

# Logging

Framework

Microsoft.Extensions.Logging

Providers

Console

File

Application Insights (Future)

Serilog (Optional)

---

# Configuration

Framework

Microsoft Configuration

Sources

appsettings.json

Environment Variables

Azure Key Vault (Future)

Secrets Manager (Future)

---

# Secret Management

Development

User Secrets

Production

Azure Key Vault

AWS Secrets Manager

HashiCorp Vault

Never store secrets in Git.

---

# Validation

Framework

FluentValidation

Reason

Clean separation of validation rules.

---

# Mapping

Preferred

Manual Mapping

Future

Mapper library only if justified.

Avoid unnecessary mapping libraries.

---

# Background Processing

Current

BackgroundService

Future

Hangfire

Azure Functions

Worker Services

---

# API Design

REST

OpenAPI (Swagger)

Future

GraphQL

---

# Connector Framework

Pattern

Strategy Pattern

Factory Pattern

Interface

IDataSourceConnector

Supported Connectors

SQL Server

Oracle

MySQL

PostgreSQL

SQLite

REST

SAP

SharePoint

Salesforce

CSV

Excel

PDF

---

# AI Engine

Language

Python

Frameworks

LangGraph

LangChain

LlamaIndex

OpenAI SDK

Purpose

Agent orchestration

RAG

Semantic Search

Prompt Engineering

Reason

Python ecosystem is the industry standard for AI.

---

# LLM Providers

Current

OpenAI

Future

Azure OpenAI

Claude

Gemini

Ollama

Local Models

The application must remain provider-independent.

---

# Embeddings

Current

OpenAI Embeddings

Future

Sentence Transformers

Azure Embeddings

Local Embeddings

---

# Vector Database

Phase 1

None

Phase 2

Qdrant

Future Options

Pinecone

Azure AI Search

Weaviate

Milvus

Selection will be revisited after MVP.

---

# Caching

Framework

IMemoryCache

Future

Redis

Distributed Cache

---

# Scheduling

Current

BackgroundService

Future

Hangfire

Quartz.NET

---

# Unit Testing

Framework

xUnit

Mocking

Moq

Assertions

FluentAssertions

---

# Integration Testing

Framework

ASP.NET Test Host

Test Database

SQL Server LocalDB

---

# Documentation

Markdown

PlantUML

Architecture Decision Records

Feature Specifications

---

# AI Development

Architecture

ChatGPT

Implementation

Codex

Reviews

ChatGPT

Never allow AI to redesign approved architecture.

---

# Quality Tools

Static Analysis

.NET Analyzers

Formatting

.editorconfig

Nullable Reference Types

Enabled

Warnings

Treat important warnings as build issues where appropriate.

---

# Security

Encryption

AES

Hashing

PBKDF2

HTTPS

Required

SQL Injection

Parameterized Queries

XSS

Input Validation

CSRF

ASP.NET Protection

Secrets

External Secret Store

---

# Deployment

Current

Windows Server

Future

Azure App Service

Docker (optional)

Kubernetes (future)

Cloud-ready architecture should be maintained.

---

# Monitoring

Logging

Health Checks

Performance Metrics

Application Insights (future)

OpenTelemetry (future)

---

# Technology Selection Principles

Choose technologies that are:

- Enterprise proven
- Well documented
- Long-term supported
- Maintainable
- Secure
- Widely adopted

Avoid technologies because they are fashionable.

Every new technology must solve a real business or technical problem.

---

# Approved Alternatives

| Category   | Primary           | Approved Alternative                |
| ---------- | ----------------- | ----------------------------------- |
| IDE        | VS Code           | Visual Studio 2026                  |
| UI         | Blazor Server     | Blazor WASM                         |
| ORM        | EF Core           | Dapper                              |
| Validation | FluentValidation  | Built-in Validation                 |
| Logging    | Microsoft Logging | Serilog                             |
| AI         | LangGraph         | Semantic Kernel (future evaluation) |
| Testing    | xUnit             | NUnit (only if justified)           |

---

# Guiding Principle

Technology choices must always support the long-term vision of PragyaAI as a scalable, secure, extensible Enterprise Knowledge Intelligence Platform.

Architecture quality is more important than using the latest technology.
