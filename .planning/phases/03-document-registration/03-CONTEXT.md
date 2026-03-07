# Phase 3: Document Registration - Context

**Gathered:** 2026-03-07
**Status:** Ready for planning

<vision>
## How This Should Work

Full registration form on a single page — clerk fills in all fields (subject, category, source org, urgency, confidentiality, direction, sender name, etc.) and uploads the scanned document file in one go. Reference numbers and barcodes are auto-generated on save.

The document list view should support both a dense table layout (sortable columns: ref#, subject, date, status, org, category) and a card view, with a toggle to switch between them. Table is default for power users who need to scan quickly.

After registration, the document appears in the list immediately. The document detail page shows all metadata and the uploaded file.

</vision>

<essential>
## What Must Be Nailed

- **Complete end-to-end registration** — All fields, file upload, validation, save to DB. This is the core workflow clerks will use dozens of times daily.
- **Reference number generation** — XXXX/و/YYYY (incoming) and XXXX/ص/YYYY (outgoing) with yearly reset, unique constraint
- **Barcode generation** — ECS-YYYY-NNNNNN from global SequenceNumber, Code 128
- **File upload and storage** — PDF upload, stored as {id}_v1.pdf, never overwrite

</essential>

<boundaries>
## What's Out of Scope

- PDF viewing / barcode drag-to-place — that's Phase 4
- Workflow transitions (approve/reject/sent) — that's Phase 5
- Topic auto-threading and document linking — that's Phase 6
- Advanced search and filtering — Phase 7 (basic list only here)

</boundaries>

<specifics>
## Specific Ideas

- Single-page form with all fields visible (not multi-step wizard)
- Drag-and-drop file upload area
- Document list with table/card view toggle
- Document detail page showing all metadata

</specifics>

<notes>
## Additional Context

User is interested in exploring multimodal LLM API calls (Claude/GPT-4o) as an alternative to traditional OCR for extracting metadata from scanned Arabic documents. This would be a future optional feature — only for Public/Internal documents, with admin toggle, never for Confidential/Secret/TopSecret. HTTPS provides encryption in transit; data sovereignty for government docs needs policy review. Noted for future consideration, not this phase.

</notes>

---

*Phase: 03-document-registration*
*Context gathered: 2026-03-07*
