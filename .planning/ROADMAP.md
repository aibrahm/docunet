# Roadmap: ECS FileNet DMS (Blazor Rebuild)

## Overview

Clean rebuild of the Egyptian Commercial Service document management system as a Blazor Server application. Replaces the Avalonia desktop client with browser-based UI, restructures for SQLite + ASP.NET Identity. Delivers complete correspondence management with barcode tracking, conversation threading (مواضيع), admin workflows, and full audit trails.

## Domain Expertise

None

## Phases

- [x] **Phase 1: Cleanup & Foundation** - Remove Avalonia, scaffold Blazor Server, restructure domain models + EF Core
- [x] **Phase 2: Authentication & Authorization** - ASP.NET Identity, cookie auth, roles, confidentiality access control
- [ ] **Phase 3: Document Registration** - Incoming document form, file upload, ref number + barcode generation
- [x] **Phase 4: PDF Operations** - PDF.js viewer, barcode drag-to-place, page 1 replacement, PDFSharp integration
- [ ] **Phase 5: Document Workflow** - Outgoing flow (Draft/Approved/Sent), admin review, status transitions, timeline
- [ ] **Phase 6: Topics & Links** - Topics auto-threading, Response To / References links, topic timeline
- [ ] **Phase 7: Search & Filtering** - Global search, document list filters, barcode/ref quick lookup
- [ ] **Phase 8: Notifications & Deadlines** - Urgency deadlines, overdue detection, admin reminders, dashboard alerts
- [ ] **Phase 9: Reports & Dashboard** - Filterable reports, Excel/PDF export, admin dashboard with statistics
- [ ] **Phase 10: Deployment & Operations** - Windows service, auto-update with SHA256, daily backups, migration

## Phase Details

### Phase 1: Cleanup & Foundation
**Goal**: Remove Avalonia desktop project, clean up Shared models to match new requirements, scaffold Blazor Server project with EF Core + SQLite (WAL mode), seed database schema
**Depends on**: Nothing (first phase)
**Research**: Unlikely (established .NET patterns)
**Plans**: 3 plans

Plans:
- [x] 01-01: Remove Avalonia project, restructure solution for Blazor Server
- [x] 01-02: Clean up and extend domain models (Document, Topic, Timeline, enums)
- [x] 01-03: Scaffold Blazor Server project with EF Core, SQLite WAL, and base layout

### Phase 2: Authentication & Authorization
**Goal**: Working login/logout, user management, role-based access (Admin/Clerk), confidentiality-level filtering on all queries
**Depends on**: Phase 1
**Research**: Unlikely (ASP.NET Identity is well-established)
**Plans**: 2 plans

Plans:
- [x] 02-01: ASP.NET Identity setup with cookie auth, login/logout pages
- [x] 02-02: Role system (Admin/Clerk), user management UI, confidentiality access control

### Phase 3: Document Registration
**Goal**: Clerk can register incoming documents with all required fields, auto-generated ref numbers (XXXX/و/YYYY) and barcodes (ECS-YYYY-NNNNNN), file upload
**Depends on**: Phase 2
**Research**: Unlikely (CRUD + file upload)
**Plans**: 3 plans

Plans:
- [x] 03-01: Document service layer with CRUD, ref# generation, barcode, deadline calc
- [x] 03-02: Document registration Blazor page with all fields and file upload
- [x] 03-03: Document list (table/card toggle) and document detail page

### Phase 4: PDF Operations
**Goal**: Inline PDF viewing with PDF.js, interactive barcode drag-to-place on page 1, page 1 replacement after admin signs (re-scan), print page 1
**Depends on**: Phase 3
**Research**: Likely (PDF.js integration in Blazor, PDFSharp barcode overlay)
**Research topics**: PDF.js Blazor interop patterns, PDFSharp page manipulation API, barcode rendering on PDF
**Plans**: 3 plans

Plans:
- [x] 04-01: PDF.js inline viewer integration via JS interop
- [x] 04-02: Interactive barcode drag-to-place on page 1 (PDFSharp overlay)
- [x] 04-03: Page 1 replacement (re-scan) and print page 1

### Phase 5: Document Workflow
**Goal**: Complete outgoing document flow (Draft/Approved/Sent), admin review actions, document timeline with all events, status transitions
**Depends on**: Phase 4
**Research**: Unlikely (internal business logic)
**Plans**: 3 plans

Plans:
- [ ] 05-01: Outgoing document registration (draft metadata, no file yet)
- [ ] 05-02: Admin approval flow, status transitions (Draft/Approved/Sent)
- [ ] 05-03: Document timeline (chronological events with OldValue/NewValue audit trail)

### Phase 6: Topics & Links
**Goal**: Topics system — auto-created from first letter, auto-threaded replies, manual tagging, topic timeline view. Two link types: Response To (single) and References (multiple)
**Depends on**: Phase 5
**Research**: Unlikely (relational data patterns)
**Plans**: 3 plans

Plans:
- [ ] 06-01: Topic model, auto-creation from subject, auto-threading via Response To chain
- [ ] 06-02: Document linking — Response To (single) and References (multiple), search by ref/barcode/subject
- [ ] 06-03: Topic management UI, topic timeline view, manual tagging

### Phase 7: Search & Filtering
**Goal**: Global search across ref number, barcode, subject, organization, sender, topic, date range. Document list with all filters. Quick barcode lookup.
**Depends on**: Phase 6
**Research**: Unlikely (SQLite FTS or LIKE queries)
**Plans**: 2 plans

Plans:
- [ ] 07-01: Global search implementation (multi-field search, date range)
- [ ] 07-02: Document list view with filterable columns and quick lookup

### Phase 8: Notifications & Deadlines
**Goal**: Urgency deadline calculation (Normal 7d, Urgent 5d, VeryUrgent 48h, Custom), automatic overdue detection via IHostedService, admin-set reminders, dashboard notification panel
**Depends on**: Phase 7
**Research**: Unlikely (IHostedService is standard)
**Plans**: 2 plans

Plans:
- [ ] 08-01: Deadline calculation and overdue detection background service
- [ ] 08-02: Admin/clerk reminders, notification UI, dashboard alert panel

### Phase 9: Reports & Dashboard
**Goal**: Admin dashboard with document statistics and overdue alerts. Filterable reports by date range, subject, org, direction, category, urgency, confidentiality, topic, status. Excel export (ClosedXML), PDF export.
**Depends on**: Phase 8
**Research**: Unlikely (ClosedXML is straightforward)
**Plans**: 3 plans

Plans:
- [ ] 09-01: Admin dashboard with statistics, charts, overdue alerts
- [ ] 09-02: Filterable report builder with all filter dimensions
- [ ] 09-03: Excel export (ClosedXML) and PDF export

### Phase 10: Deployment & Operations
**Goal**: Package as Windows service, auto-update mechanism from hosted URL with SHA256 verification, daily automated backups (30-day retention), migration guide from old system
**Depends on**: Phase 9
**Research**: Likely (auto-update mechanism design)
**Research topics**: Self-update patterns for .NET services, SHA256 verification flow, Windows service restart after update
**Plans**: 3 plans

Plans:
- [ ] 10-01: Windows service packaging and installation
- [ ] 10-02: Auto-update mechanism with SHA256 verification
- [ ] 10-03: Automated backup service (daily, 30-day retention) and migration guide

## Progress

**Execution Order:**
Phases execute in numeric order: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Cleanup & Foundation | 3/3 | Complete | 2026-03-06 |
| 2. Authentication & Authorization | 2/2 | Complete | 2026-03-06 |
| 3. Document Registration | 3/3 | Complete | 2026-03-07 |
| 4. PDF Operations | 3/3 | Complete | 2026-03-07 |
| 5. Document Workflow | 0/3 | Not started | - |
| 6. Topics & Links | 0/3 | Not started | - |
| 7. Search & Filtering | 0/2 | Not started | - |
| 8. Notifications & Deadlines | 0/2 | Not started | - |
| 9. Reports & Dashboard | 0/3 | Not started | - |
| 10. Deployment & Operations | 0/3 | Not started | - |
