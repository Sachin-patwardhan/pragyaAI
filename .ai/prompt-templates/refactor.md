# Refactor Prompt Template

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Purpose

Use this template to request a safe refactor that improves readability,
maintainability, or architecture compliance without changing behavior.

## Instructions

- Preserve externally observable behavior unless explicitly approved.
- Keep the change focused and incremental.
- Improve naming, duplication, structure, or boundaries only where justified.
- Verify the solution still builds successfully.

## Template

```text
Refactor Goal:
<what should be improved>

Current Concern:
<what is hard to read, maintain, or extend>

Success Criteria:
- Behavior preserved
- Architecture respected
- Readability improved
- Build passes

Notes:
- Avoid unrelated cleanup
- Avoid unnecessary abstractions
- Prefer small, safe changes
```

## Related Documents

- [.ai/project-context.md](../project-context.md)
- [.ai/architect-system-prompt.md](../architect-system-prompt.md)
- [.ai/coding-standards.md](../coding-standards.md)

