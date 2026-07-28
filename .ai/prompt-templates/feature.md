# Feature Prompt Template

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Purpose

Use this template to request implementation of a single approved feature or milestone.

## Instructions

- Read the relevant project documents before implementing.
- Implement only the requested scope.
- Respect all approved architecture and terminology.
- Do not modify unrelated files.
- Do not introduce unnecessary dependencies.
- Stop after build verification.

## Template

```text
Feature: <feature-name>
Milestone: <milestone-id>
Objective:
<describe the business objective>

Scope:
- <item 1>
- <item 2>

Constraints:
- Follow .ai/project-context.md
- Follow .ai/coding-standards.md
- Follow docs/FeatureSpecifications/<feature>.md

Expected Output:
1. Explain the approach briefly.
2. List files created or modified.
3. Implement only the approved scope.
4. Verify the solution builds successfully.
5. Summarize the work completed.
6. Suggest a Conventional Commit message.
7. Stop and wait for review.
```

## Related Documents

- [.ai/project-context.md](../project-context.md)
- [.ai/codex-system-prompt.md](../codex-system-prompt.md)
- [.ai/coding-standards.md](../coding-standards.md)
- [docs/FeatureSpecifications](../../docs/FeatureSpecifications)

