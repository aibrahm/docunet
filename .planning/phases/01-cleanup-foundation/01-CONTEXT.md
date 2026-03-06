# Phase 1: Cleanup & Foundation - Context

**Gathered:** 2026-03-06
**Status:** Ready for planning

<vision>
## How This Should Work

Surgical migration — not a scorched earth rebuild. Keep the server project skeleton and patterns (controllers, DI setup, folder structure) but rewrite the internals for the new stack: SQLite instead of SQL Server, ASP.NET Identity instead of JWT/Windows auth, new domain models built from the REQUIREMENTS.md spec.

Delete the Avalonia desktop project entirely — it's fully replaced by Blazor Server UI. Scaffold a new Blazor Server project alongside the existing server.

The Shared project gets rewritten with clean domain models that match the new requirements exactly. No carrying forward old field shapes or assumptions.

By the end of this phase: a running Blazor Server app with correct domain models, EF Core + SQLite with WAL mode, and a bare navigation shell in the browser. Nothing pretty, nothing with business logic — just a solid foundation.

</vision>

<essential>
## What Must Be Nailed

- **Clean domain models** — Get the data model right from the REQUIREMENTS.md spec. Document, Topic, Timeline, Links, all enums. Everything else builds on this. This is the #1 priority.
- **Correct database schema** — EF Core migrations producing a clean SQLite database with WAL mode. No legacy baggage.
- **Running Blazor shell** — Basic but functional. Loads in browser, has navigation structure, connects to the database.

</essential>

<boundaries>
## What's Out of Scope

- No UI polish — don't spend time on styling or layout. Just get the scaffold working. Pretty comes later.
- No business logic — don't implement workflows, ref number generation, barcode logic, or any document processing. Just models + basic CRUD scaffold.
- No signatures, scanner integration, archive module, or OCR — strip all legacy features that aren't in the new requirements. Only model what's specified.
- No authentication (that's Phase 2)
- No file upload or PDF handling (that's Phases 3-4)

</boundaries>

<specifics>
## Specific Ideas

- Rewrite models from the REQUIREMENTS.md spec — don't evolve existing ones. Old fields that don't match get dropped.
- Strip everything from old system that's not in new requirements: signatures, scanner, archive, OCR hooks.
- Keep server project structure (Program.cs, DI pattern, folder layout) but rewrite service internals.
- SQLite with WAL mode + Cache=Shared for concurrent access.

</specifics>

<notes>
## Additional Context

The existing codebase has 17 phases of Avalonia-era work. There's significant cleanup needed — the user described it as "a lot of bullshit." The surgical approach preserves what's useful (server skeleton) while rebuilding everything else from the clear requirements spec that was created during this conversation.

Key principle: models-first. The domain model is the foundation everything else builds on. Get it right now, avoid pain later.

</notes>

---

*Phase: 01-cleanup-foundation*
*Context gathered: 2026-03-06*
