# Summary Template

Use this template structure for `{phase}-{plan}-SUMMARY.md` files.

---

```yaml
---
phase: 13-electronic-signatures
plan: NN
status: complete
completed: YYYY-MM-DD
subsystem: signatures
tags: [signature, workflow, ui]
requires: [13-01]  # Prior plans this depends on
provides: [signature-model | signature-api | signature-ui]  # What this plan provides
affects: []  # Future phases this affects
tech-stack:
  added: []  # New dependencies
  patterns: []  # Patterns established
key-decisions:
  - decision: "description"
key-files:
  - path/to/key/file.cs
---
```

# Phase 13 Plan NN: [Name] Summary

**[One-line summary of what was accomplished]**

## Accomplishments

- [Key outcome 1]
- [Key outcome 2]
- [Key outcome 3]

## Files Created/Modified

| File | Description |
|------|-------------|
| `path/to/file.cs` | Description |

## Decisions Made

[Key decisions and rationale, or "None"]

## Issues Encountered

[Problems and resolutions, or "None"]

## Next Step

[If more plans in phase: "Ready for 13-NN-PLAN.md"]
[If last plan: "Phase 13 complete, ready for Phase 14"]
