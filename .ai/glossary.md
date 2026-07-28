# PragyaAI-V2 Glossary

Version: 1.0

Status: Approved

Owner: Chief Software Architect

---

# Purpose

This glossary defines the official terminology used throughout PragyaAI.

All developers, architects, technical writers, AI assistants (ChatGPT and Codex), and stakeholders must use these terms consistently.

Avoid synonyms unless explicitly approved.

This document serves as the Ubiquitous Language for the project.

---

# A

## Administrator

A user responsible for configuring and managing PragyaAI.

Responsibilities include:

- Register Data Sources
- Configure Connectors
- Manage Users
- Configure AI
- Manage Security

---

## Aggregate

A Domain Driven Design concept representing a cluster of related entities treated as a single consistency boundary.

Example

DataSource

---

## AI Engine

The subsystem responsible for:

- Prompt execution
- Agent orchestration
- Retrieval Augmented Generation (RAG)
- LLM communication

Current implementation:

Python

---

## AI Provider

An implementation capable of communicating with an LLM.

Examples

OpenAI

Azure OpenAI

Claude

Gemini

Ollama

---

# B

## Business Knowledge

Information understood in business language rather than technical terminology.

Example

Instead of

SalesOrderHeader

Business Knowledge

Customer Sales Orders

---

# C

## Connector

A software component responsible for communicating with an enterprise system.

Every connector implements

IDataSourceConnector

Examples

SQL Server Connector

Oracle Connector

REST Connector

SAP Connector

---

## Connection Test

Validation that confirms PragyaAI can successfully connect to a registered enterprise system.

---

## CQRS

Command Query Responsibility Segregation.

Commands modify data.

Queries read data.

Never combine business updates with read operations unnecessarily.

---

# D

## Data Source

A registered enterprise system that PragyaAI can communicate with.

Examples

SQL Server

Oracle

REST API

SharePoint

SAP

---

## Data Source Type

Defines the type of enterprise system.

Examples

SQL Server

Oracle

MySQL

REST API

SharePoint

---

## Domain

The business layer containing:

- Entities
- Business Rules
- Value Objects
- Aggregates

The Domain has no knowledge of infrastructure.

---

## Domain Entity

A business object with identity.

Example

DataSource

---

## DTO

Data Transfer Object.

Used for communication between layers.

Must not contain business logic.

---

# E

## Enterprise Knowledge

Business understanding generated from enterprise metadata.

Example

Technical Name

CustomerMaster

Enterprise Knowledge

Customer Information

---

## Entity

A business object identified by a unique identity.

Entities change over time.

---

# F

## Feature

A unit of functionality delivered to users.

Example

Data Source Management

---

## Factory

Creates objects while hiding construction details.

Example

IDataSourceConnectorFactory

---

# G

## Gateway

A component that provides access to external systems.

Examples

AI Gateway

REST Gateway

---

# H

## Handler

Processes a Command or Query.

Example

RegisterDataSourceHandler

---

# I

## Interface

Defines a contract without implementation.

Example

IDataSourceRepository

---

## Infrastructure

The technical implementation layer.

Contains

Database

Messaging

External APIs

File Storage

Infrastructure must never contain business rules.

---

# K

## Knowledge Engine

Transforms technical metadata into business knowledge.

Responsibilities

Business Glossary

Semantic Relationships

Knowledge Graph

Business Context

---

# L

## Layer

One architectural boundary.

Examples

Domain

Application

Persistence

Presentation

---

## LLM

Large Language Model.

Examples

GPT

Claude

Gemini

Llama

---

# M

## Metadata

Information describing enterprise assets.

Examples

Database

Schema

Table

Column

View

Stored Procedure

Relationship

---

## Metadata Discovery

The process of reading enterprise metadata from connected systems.

---

## Milestone

A buildable development checkpoint within a feature.

---

# P

## Persistence

Layer responsible for data storage.

Contains

DbContext

Repositories

Configurations

Migrations

---

## Presentation

User interface layer.

Current technology

Blazor Server

---

## Product Backlog

The prioritized list of all planned product work.

---

# Q

## Query

Read-only application request.

Must not modify state.

---

# R

## Repository

Abstraction over data storage.

Repositories belong to the Persistence layer.

Interfaces belong to the Application layer.

---

## RAG

Retrieval Augmented Generation.

Combines enterprise knowledge with LLM responses.

---

# S

## Shared Kernel

Common reusable project components.

Examples

Result

Error

Value Objects

Common Interfaces

---

## Sprint

A planned development iteration.

Current duration

Flexible

---

## Strategy Pattern

Design pattern enabling interchangeable implementations.

Used for connectors.

---

# T

## Task

The smallest implementation unit assigned to Codex.

Expected completion

30–60 minutes

---

# U

## User Story

A functional requirement written from the user's perspective.

Format

As a...

I want...

So that...

---

## Ubiquitous Language

The shared vocabulary used consistently across the project.

This glossary defines the Ubiquitous Language for PragyaAI.

---

# V

## Value Object

An immutable domain object without identity.

Examples

ConnectionSettings

ServerAddress

DatabaseName

---

## Vertical Slice

A feature implemented across all required layers rather than by technical layer alone.

Example

Register Data Source

Domain

↓

Application

↓

Persistence

↓

Presentation

---

# W

## Workflow

The approved development lifecycle.

Architecture

↓

Specification

↓

Implementation

↓

Build

↓

Review

↓

Commit

↓

Push

---

# Terminology Rules

Always use:

Data Source

Never:

Database Connection

---

Always use:

Connector

Never:

Database Provider

---

Always use:

Enterprise Knowledge

Never:

AI Memory

---

Always use:

Metadata Discovery

Never:

Schema Reader

---

Always use:

Knowledge Engine

Never:

Metadata Processor

---

Always use:

Application Layer

Never:

Business Layer

---

Always use:

Persistence Layer

Never:

Data Layer

---

Always use:

Presentation Layer

Never:

UI Layer

---

# AI Instructions

ChatGPT and Codex must use the terminology defined in this document.

If a synonym is encountered, normalize it to the approved term.

Do not invent new architectural terms without updating this glossary.

---

# Guiding Principle

A shared language reduces ambiguity, improves communication, and ensures that business stakeholders, architects, developers, and AI assistants describe the system in the same way.

This glossary is the authoritative vocabulary for PragyaAI-V2.
