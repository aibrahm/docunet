# Roadmap: ECS FileNet

## Overview

Build a modern document management system for the Egyptian Commercial Service. Starting with foundation and database, then adding authentication, document management, Arabic OCR search, document linking, workflow routing, scanner integration, document viewer, analytics dashboard, bilingual UI, and system operations. Development on Mac with Avalonia UI, deployment to Windows with SQL Server.

## Domain Expertise

None (no matching expertise files available)

## Phases

- [x] **Phase 1: Foundation** - Project structure, Avalonia UI, Docker SQL Server, basic app shell ✓
- [x] **Phase 2: Database & Storage** - SQL Server schema, EF Core, document file storage, version history ✓
- [x] **Phase 3: Authentication** - Windows auth, role-based permissions, dev bypass for Mac ✓
- [x] **Phase 4: Document Core** - CRUD, metadata, reference numbers, attachments, categories ✓
- [x] **Phase 5: Arabic OCR & Search** - Tesseract OCR, full-text search, metadata search ✓
- [x] **Phase 6: Document Linking** - Parent-child links, topic extraction, semantic suggestions ✓
- [ ] **Phase 7: Workflow Engine** - Ad-hoc routing, approve/reject/comment, status tracking
- [ ] **Phase 8: Scanner Integration** - TWAIN/WIA, drag-drop import, file picker fallback
- [ ] **Phase 9: Document Viewer** - In-app viewer, annotations, QR codes
- [ ] **Phase 10: Dashboard & Analytics** - Pending counts, charts, flow analytics
- [ ] **Phase 11: Bilingual UI** - RTL support, Arabic/English switching
- [ ] **Phase 12: System Operations** - Audit trail, backups, server packaging, deployment

## Phase Details

### Phase 1: Foundation ✓ COMPLETE
**Goal**: Project structure and development environment that runs on Mac and Windows
**Depends on**: Nothing (first phase)
**Research**: Unlikely (established .NET/Avalonia patterns)
**Plans**: 2/2 complete
- 01-01: Project setup (solution, Docker, config) ✓
- 01-02: App shell UI with navigation ✓
**Completed**: 2026-01-16

### Phase 2: Database & Storage ✓ COMPLETE
**Goal**: Core data persistence with SQL Server and file storage
**Depends on**: Phase 1
**Research**: Unlikely (standard EF Core patterns)
**Plans**: 2/2 complete
- 02-01: EF Core setup and domain models ✓
- 02-02: Migrations, file storage, and DI ✓
**Completed**: 2026-01-16

### Phase 3: Authentication ✓ COMPLETE
**Goal**: Windows authentication with role-based permissions
**Depends on**: Phase 2
**Research**: Completed (Windows auth in cross-platform context)
**Plans**: 2/2 complete
- 03-01: Auth service abstraction (interface, Windows/Dev implementations) ✓
- 03-02: DI integration with platform detection ✓
**Completed**: 2026-01-17

### Phase 4: Document Core ✓ COMPLETE
**Goal**: Basic document CRUD with metadata and attachments
**Depends on**: Phase 3
**Research**: Unlikely (standard CRUD patterns)
**Plans**: 3/3 complete
- 04-01: DocumentService (interface, CRUD, version/attachment management) ✓
- 04-02: CategoryService (CRUD, seeder, soft-delete) ✓
- 04-03: Documents UI (DataGrid, search, detail panel) ✓
**Completed**: 2026-01-17

### Phase 5: Arabic OCR & Search ✓ COMPLETE
**Goal**: Full-text search in Arabic and English via OCR
**Depends on**: Phase 4
**Research**: Complete ✓
**Plans**: 3/3 complete
- 05-01: OCR Service Infrastructure (Tesseract, Magick.NET, preprocessing) ✓
- 05-02: Text Extraction Pipeline (PdfPig, extraction coordinator, background processing) ✓
- 05-03: SQL Server Full-Text Search (FTS catalog, search service, UI integration) ✓
**Completed**: 2026-01-17

### Phase 6: Document Linking ✓ COMPLETE
**Goal**: Parent-child relationships and semantic document suggestions
**Depends on**: Phase 5
**Research**: Complete ✓
**Plans**: 3/3 complete
- 06-01: Data Infrastructure (DocumentLink, DocumentKeyword entities, migrations, ArabicTextNormalizer) ✓
- 06-02: Keyword Extraction Service (Arabic stop words, TF scoring, DocumentLinkingService) ✓
- 06-03: Document Linking UI (Related Documents panel, LinkDocumentDialog, suggestions) ✓
**Completed**: 2026-01-19

### Phase 7: Workflow Engine
**Goal**: Ad-hoc routing with approval actions
**Depends on**: Phase 4
**Research**: Unlikely (internal workflow patterns)
**Plans**: TBD

### Phase 8: Scanner Integration
**Goal**: Direct scanner capture and drag-drop import
**Depends on**: Phase 4
**Research**: Likely (TWAIN/WIA)
**Research topics**: TWAIN libraries for .NET, WIA COM interop, cross-platform scanner abstraction
**Plans**: TBD

### Phase 9: Document Viewer
**Goal**: In-app viewer with annotations and QR codes
**Depends on**: Phase 4
**Research**: Likely (document rendering)
**Research topics**: PDF/TIF viewer for Avalonia, annotation overlay approach, QR generation
**Plans**: TBD

### Phase 10: Dashboard & Analytics
**Goal**: At-a-glance status and visual analytics
**Depends on**: Phase 7
**Research**: Unlikely (standard charting)
**Plans**: TBD

### Phase 11: Bilingual UI
**Goal**: Full Arabic RTL support with language switching
**Depends on**: Phase 1
**Research**: Likely (RTL in Avalonia)
**Research topics**: Avalonia RTL support, localization patterns, bidirectional text handling
**Plans**: TBD

### Phase 12: System Operations
**Goal**: Production-ready deployment with audit and backups
**Depends on**: Phases 1-11
**Research**: Unlikely (standard deployment patterns)
**Plans**: TBD

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation | 2/2 | Complete ✓ | 2026-01-16 |
| 2. Database & Storage | 2/2 | Complete ✓ | 2026-01-16 |
| 3. Authentication | 2/2 | Complete ✓ | 2026-01-17 |
| 4. Document Core | 3/3 | Complete ✓ | 2026-01-17 |
| 5. Arabic OCR & Search | 3/3 | Complete ✓ | 2026-01-17 |
| 6. Document Linking | 3/3 | Complete ✓ | 2026-01-19 |
| 7. Workflow Engine | 0/TBD | Not started | - |
| 8. Scanner Integration | 0/TBD | Not started | - |
| 9. Document Viewer | 0/TBD | Not started | - |
| 10. Dashboard & Analytics | 0/TBD | Not started | - |
| 11. Bilingual UI | 0/TBD | Not started | - |
| 12. System Operations | 0/TBD | Not started | - |
