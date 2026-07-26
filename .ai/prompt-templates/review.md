# Review Prompt Template

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Purpose

Use this template when requesting a code, documentation, architecture, or design review.

## Instructions

- Focus on correctness, architecture, maintainability, security, and performance.
- Identify risks, regressions, and missing tests.
- Keep findings prioritized by severity.
- Avoid rewriting the implementation unless explicitly requested.

## Template

```text
Review Request

Context:
<what was changed and why>

Files:
- <absolute path 1>
- <absolute path 2>

Review Focus:
- Architecture compliance
- Domain correctness
- Security
- Performance
- Test coverage
- Documentation consistency

Expected Output:
1. Findings ordered by severity.
2. Open questions or assumptions.
3. Short change summary.
4. Residual risks or testing gaps.
```

## Related Documents

- [.ai/project-context.md](../project-context.md)
- [.ai/architect-system-prompt.md](../architect-system-prompt.md)
- [.ai/coding-standards.md](../coding-standards.md)
- [docs/DefinitionOfDone.md](../../docs/DefinitionOfDone.md)

