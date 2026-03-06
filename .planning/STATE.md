# Project State

## Project Reference

See: .planning/PROJECT.md (updated 2026-03-06)

**Core value:** Enable clerks to register, track, and route government correspondence reliably — with barcode stamping, admin review workflows, conversation threading, deadline tracking, and full audit trails
**Current focus:** Phase 1 — Cleanup & Foundation (Blazor rebuild)

## Current Position

Phase: 1 of 10 (Cleanup & Foundation)
Plan: Not started
Status: Ready to plan
Last activity: 2026-03-06 — Blazor rebuild roadmap created (10 phases)

Progress: ░░░░░░░░░░ 0%

## Performance Metrics

**Velocity:**
- Total plans completed: 0
- Average duration: —
- Total execution time: 0 hours

**By Phase:**

| Phase | Plans | Total | Avg/Plan |
|-------|-------|-------|----------|
| — | — | — | — |

**Recent Trend:**
- Last 5 plans: —
- Trend: —

## Accumulated Context

### Decisions

Decisions are logged in PROJECT.md Key Decisions table.
Recent decisions affecting current work:

- Blazor Server replaces Avalonia desktop (browser-only clients, single server update)
- SQLite with WAL mode replaces SQL Server (lightweight, no separate DB server)
- ASP.NET Identity with cookie auth replaces Windows auth
- PDFSharp for PDF manipulation (page replace + barcode overlay)
- PDF.js for inline browser viewing
- ClosedXML for Excel export
- Topics split: PrimaryTopicId (conversation 1:1) + DocumentTopicTag (classification M:N)
- Reference numbers: 0012/و/2026 format (yearly reset, UNIQUE)
- Barcode: ECS-2026-000152 (global SequenceNumber, Code 128)
- Calendar days for deadlines (not business days)
- File versioning: {id}_v1.pdf, {id}_v2.pdf (never overwrite)
- OCR tabled for later (Arabic OCR too unreliable on scans)

### Deferred Issues

None yet.

### Pending Todos

None yet.

### Blockers/Concerns

None yet.

## Session Continuity

Last session: 2026-03-06
Stopped at: Blazor rebuild roadmap created
Resume file: None
