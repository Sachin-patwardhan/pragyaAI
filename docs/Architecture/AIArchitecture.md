# PragyaAI-V2 AI Architecture

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Table of Contents

- [Purpose](#purpose)
- [AI Principles](#ai-principles)
- [Provider Independence](#provider-independence)
- [AI Workflow](#ai-workflow)
- [AI Diagram](#ai-diagram)
- [Cross References](#cross-references)

---

## Purpose

The AI architecture defines how PragyaAI integrates with AI capabilities
without coupling core business logic to a specific model provider.

## AI Principles

- AI is separate from core business rules.
- Providers must remain replaceable.
- AI orchestration should be governed and auditable.
- The platform should support future provider expansion.

## Provider Independence

Current and future providers may include:

- OpenAI
- Azure OpenAI
- Claude
- Gemini
- Ollama
- Local models

Application and Domain layers must not depend on a specific provider SDK.

## AI Workflow

1. A user or workflow requests an AI capability.
2. The platform routes the request through an AI abstraction.
3. The AI orchestration layer selects the provider and strategy.
4. The response is normalized and returned to the application.

## AI Diagram

```plantuml
@startuml
actor User
rectangle "PragyaAI Web / Application" as App
rectangle "AI Gateway" as Gateway
rectangle "AI Orchestration" as Orchestration
rectangle "Provider Adapter" as Adapter
rectangle "LLM Provider" as Provider

User --> App : AI request
App --> Gateway : abstraction
Gateway --> Orchestration : policy / routing
Orchestration --> Adapter : provider-specific call
Adapter --> Provider : completion / embedding / reasoning
Provider --> Adapter : response
Adapter --> Orchestration : normalized result
Orchestration --> Gateway : final output
Gateway --> App : response
@enduml
```

## Cross References

- [Architecture Overview](ArchitectureOverview.md)
- [Security Architecture](SecurityArchitecture.md)
- [Feature 005 - AI Gateway](../FeatureSpecifications/Feature-005-AI-Gateway.md)
- [Project Context](../../.ai/project-context.md)
- [Technology Stack](../../.ai/tech-stack.md)

