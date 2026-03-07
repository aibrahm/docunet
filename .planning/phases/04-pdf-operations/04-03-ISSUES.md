# UAT Issues: Phase 4 Plan 03

**Tested:** 2026-03-07
**Source:** .planning/phases/04-pdf-operations/04-03-SUMMARY.md
**Tester:** User via /gsd:verify-work

## Open Issues

### UAT-001: Replace Page 1 fails with "Synchronous reads are not supported"

**Discovered:** 2026-03-07
**Phase/Plan:** 04-03
**Severity:** Major
**Feature:** Replace Page 1 (re-scan upload)
**Description:** When uploading a PDF file to replace page 1, the operation fails with error "Failed to replace page 1: Synchronous reads are not supported."
**Expected:** Page 1 should be replaced with the uploaded PDF and the viewer should refresh
**Actual:** Error message displayed, page not replaced
**Repro:**
1. Open a document that has been barcode-stamped
2. Click "Replace Page 1"
3. Select a PDF file to upload
4. Error appears: "Synchronous reads are not supported"
**Root cause:** Blazor Server's IBrowserFile stream only supports async reads, but PDFSharp's PdfDocument constructor reads synchronously. The upload stream needs to be copied to a MemoryStream first.

## Resolved Issues

[None yet]

---

*Phase: 04-pdf-operations*
*Plan: 03*
*Tested: 2026-03-07*
