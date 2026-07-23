# Bug Fix Prompt Template

Version: 1.0
Status: Active
Review Status: Pending
Owner: PragyaAI Product Owner / Chief Software Architect

---

## Purpose

Use this template to request a narrow fix for an existing defect.

## Instructions

- Describe the defect clearly and reproducibly.
- Limit the change to the affected area.
- Preserve architecture and terminology.
- Avoid broad refactoring unless required to fix the defect.

## Template

```text
Bug Summary:
<short description of the defect>

Expected Behavior:
<what should happen>

Actual Behavior:
<what happens instead>

Reproduction Steps:
1. <step 1>
2. <step 2>
3. <step 3>

Constraints:
- Fix only the root cause
- No unrelated changes
- No unnecessary packages
- Verify the solution builds successfully

Output:
1. Brief approach
2. Files changed
3. Fix implementation
4. Build verification
5. Suggested Conventional Commit message
```

## Related Documents

- [.ai/project-context.md](../project-context.md)
- [.ai/codex-system-prompt.md](../codex-system-prompt.md)
- [.ai/coding-standards.md](../coding-standards.md)

