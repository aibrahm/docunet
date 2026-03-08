# Phase 5: Document Workflow - Context

**Gathered:** 2026-03-07
**Status:** Ready for planning

<vision>
## How This Should Work

Outgoing documents mirror the incoming workflow in reverse. A clerk creates a draft with metadata only (no file yet). The admin reviews it from a dedicated review queue and either approves or rejects it with a comment.

If rejected, the document goes back to Draft and the clerk can edit and resubmit — it cycles back for another review. If approved, the clerk prints the letter, gets the admin's physical signature, scans it, and uploads the final signed version. Then the clerk marks it as "Sent" with details (sent date, delivery method, or a note).

The admin has a dedicated "Review Queue" page showing all documents awaiting their action — not just a filter on the documents list, but a purpose-built page for reviewing.

Every action is recorded in the timeline — who did what, when, with full audit trail. Status transitions (Draft → Approved → Sent), rejections, resubmissions, file uploads — all tracked.

</vision>

<essential>
## What Must Be Nailed

- **Status transitions** — Documents move through clear states (Draft → Approved → Sent) and you always know where a document is
- **Admin approve/reject** — Simple approve or reject with optional comment. Rejection sends it back to Draft for clerk to fix and resubmit
- **Timeline completeness** — Every action recorded with who/when/what for full audit trail
- All three are equally important — they work together as one coherent workflow

</essential>

<boundaries>
## What's Out of Scope

- Topics and document linking — that's Phase 6
- Notifications and deadline alerts — that's Phase 8
- Search and filtering enhancements — that's Phase 7
- Reports and statistics — that's Phase 9

</boundaries>

<specifics>
## Specific Ideas

- **Dedicated review queue** for admins — a separate page, not just a filter on the documents list
- **Outgoing file upload happens after approval** — Draft is metadata only, file comes after admin signs the physical document
- **"Mark as Sent"** includes details — sent date, delivery method, or a note (not just a button click)
- **Rejection loops back** — rejected document returns to Draft, clerk edits and resubmits for approval

</specifics>

<notes>
## Additional Context

The outgoing flow mirrors the incoming flow symmetrically:
- Incoming: register → stamp barcode → print page 1 → admin signs → re-scan → record action → deliver
- Outgoing: draft (metadata) → admin reviews → approve/reject → clerk prints → admin signs → clerk scans + uploads → mark as sent

Internal documents may follow a simpler path but should use the same status machinery.

</notes>

---

*Phase: 05-document-workflow*
*Context gathered: 2026-03-07*
