# Architecture Prompt Template

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Purpose

Use this template for architecture, domain, and design questions that should
be answered before implementation begins.

## Instructions

- Focus on business objective, constraints, boundaries, and trade-offs.
- Do not generate implementation code unless explicitly requested.
- Align with the approved architecture and glossary.
- Make decisions that support extensibility and maintainability.

## Template

```text
Topic:
<architecture topic or feature name>

Business Objective:
<what the system must achieve>

Constraints:
- Clean Architecture
- Domain Driven Design
- CQRS
- Vertical Slice Architecture
- Approved technology stack only

Required Output:
1. Business Objective
2. Business Value
3. User Stories
4. Functional Requirements
5. Non-functional Requirements
6. Domain Model
7. Application Design
8. Security Considerations
9. Performance Considerations
10. Acceptance Criteria
11. Risks
12. Future Enhancements
```

## Related Documents

- [.ai/project-context.md](../project-context.md)
- [.ai/architect-system-prompt.md](../architect-system-prompt.md)
- [.ai/tech-stack.md](../tech-stack.md)
- [.ai/glossary.md](../glossary.md)

