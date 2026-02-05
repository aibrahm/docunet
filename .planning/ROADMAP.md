# Roadmap: ECS FileNet

## Overview

Build a comprehensive correspondence and document management system for the Egyptian Commercial Service. The system digitizes, tracks, classifies, routes, archives, and signs official correspondence. Development on Mac with Avalonia UI, deployment to Windows with SQL Server.

**Core capabilities:** Document registration, barcode tracking, structured workflows, electronic signatures, Arabic OCR search, deadline management, and full audit trail.

## Domain Expertise

None (no matching expertise files available)

## Phases

- [x] **Phase 1: Foundation** - Project structure, Avalonia UI, Docker SQL Server, basic app shell ✓
- [x] **Phase 2: Database & Storage** - SQL Server schema, EF Core, document file storage, version history ✓
- [x] **Phase 3: Authentication** - Windows auth, role-based permissions, dev bypass for Mac ✓
- [x] **Phase 4: Document Core** - CRUD, metadata, reference numbers, attachments, categories ✓
- [x] **Phase 5: Arabic OCR & Search** - Tesseract OCR, full-text search, metadata search ✓
- [x] **Phase 6: Document Linking** - Parent-child links, topic extraction, semantic suggestions ✓
- [x] **Phase 7: Server API** - ASP.NET Core Web API, secure file access, JWT auth, Cloudflare Tunnel ready ✓
- [x] **Phase 8: Extended Metadata** - Document types, urgency, confidentiality, responsible persons, deadlines ✓
- [x] **Phase 9: Workflow Engine** - Structured stages, assignments, transitions, deadline tracking ✓
- [x] **Phase 10: Scanner Integration** - TWAIN/WIA, batch scanning, quality presets, drag-drop ✓
- [x] **Phase 11: Barcode System** - Generation, printing, scanning, instant retrieval ✓
- [x] **Phase 12: Document Viewer** - In-app viewer, annotations, QR codes ✓
- [x] **Phase 13: Electronic Signatures** - Signature roles, placement, routing, verification ✓
- [x] **Phase 14: Dashboard & Analytics** - Pending counts, charts, overdue alerts, flow analytics ✓
- [x] **Phase 15: Bilingual UI** - RTL support, Arabic/English switching ✓
- [x] **Phase 16: Archiving** - Archive module, preservation, retrieval ✓
- [x] **Phase 17: System Operations** - Audit trail, backups, server packaging, deployment ✓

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
- 05-04: Enhanced OCR Pipeline — DEFERRED (optional enhancement, current OCR sufficient)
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

### Phase 7: Server API ✓ COMPLETE
**Goal**: Secure API layer for file access, authentication, and remote connectivity
**Depends on**: Phase 4
**Research**: Unlikely (standard ASP.NET Core patterns)
**Plans**: 4/4 complete
- 07-01: Server infrastructure (Shared library, Web API project, copy services) ✓
- 07-02: API controllers (Documents, Categories, Search, Files, Links) ✓
- 07-03: JWT authentication (token generation, Windows validation, [Authorize]) ✓
- 07-04: Desktop client refactor (ApiClient, API services, remove direct DB) ✓
**Completed**: 2026-01-26
**Key features**:
- ASP.NET Core Web API project (EcsFileNet.Server)
- Move all database/file operations behind API endpoints
- JWT authentication with Windows identity
- Secure file storage (local folder, not network share)
- API endpoints: /api/documents, /api/search, /api/workflow, /api/files
- Desktop client refactored to use HTTP API
- Cloudflare Tunnel ready (no special ports needed)
- Swagger/OpenAPI documentation
- CORS configuration for web/mobile clients

### Phase 8: Extended Metadata ✓ COMPLETE
**Goal**: Add document classification, urgency, confidentiality, responsible persons, and deadline fields
**Depends on**: Phase 7
**Research**: Unlikely (schema extension)
**Plans**: 3/3 complete
- 08-01: Database schema (enums, SourceEntity table, Document fields, migration) ✓
- 08-02: Server API (DTOs, SourceEntitiesController, DocumentService updates) ✓
- 08-03: Desktop UI (forms, detail view, badges, indicators) ✓
**Completed**: 2026-01-26
**Key features**:
- Document types: Incoming, Outgoing, Internal
- Sub-types: Ministerial, Authority, Departmental, Circulars, Decisions
- Source entity field with lookup
- Urgency levels: Normal, Urgent, Immediate
- Confidentiality: Public, Internal, Confidential, Top Secret
- Responsible person: Name, phone, email
- Date fields: Receipt, registration, expected completion, actual completion, follow-up

### Phase 9: Workflow Engine ✓ COMPLETE
**Goal**: Structured workflow stages with assignments and deadline tracking
**Depends on**: Phase 8
**Research**: Not needed (static AllowedTransitions dictionary sufficient for state machine)
**Plans**: 4/4 complete
- 09-01: Workflow Data Model (WorkflowStage enum, entities, migration) ✓
- 09-02: Workflow Service & API (WorkflowService, WorkflowController, DTOs) ✓
- 09-03: Desktop UI (WorkflowPanel, transitions, assignments, comments) ✓
- 09-04: Deadline Tracking (DeadlineService, Dashboard alerts) ✓
**Completed**: 2026-02-02
**Key features implemented**:
- 10-stage workflow: Draft → PendingReview → UnderReview → PendingApproval → Approved → PendingInstructions → InExecution → Completed → Archived (plus Rejected)
- WorkflowTransition entity records all stage changes with actor/timestamp
- WorkflowAssignment tracks current/historical assignments with IsActive flag
- WorkflowComment for approvals, rejections, instructions, notes
- Static AllowedTransitions dictionary validates state machine rules
- WorkflowController REST API for all workflow operations
- WorkflowPanel UserControl for Desktop UI
- DeadlineService queries overdue/due-soon/follow-up documents
- Dashboard with summary cards and action alerts on startup

### Phase 10: Scanner Integration ✓ COMPLETE
**Goal**: Direct scanner capture with batch scanning and quality options
**Depends on**: Phase 7
**Research**: Complete (NTwain for TWAIN integration)
**Plans**: 4/4 complete
- 10-01: Scanner service infrastructure (IScannerService, TwainScannerService, FallbackScannerService) ✓
- 10-02: Scanner dialog UI (ScanDocumentDialog, quality presets, ADF options) ✓
- 10-03: Drag-drop file import (DocumentsView drop zone, ImportFilesAsync) ✓
- 10-04: Scanner integration (ScanDocument command, document creation from scans) ✓
**Completed**: 2026-02-02
**Key features implemented**:
- IScannerService abstraction for platform-aware scanning
- NTwain 3.7.2 for Windows TWAIN scanner integration
- FallbackScannerService with file picker for Mac/Linux
- ScanDocumentDialog with scanner selection, quality presets (100-400 DPI), ADF/duplex options
- Drag-and-drop file import to DocumentsView
- Import Files button in toolbar
- Single page creates document with version
- Multiple pages create document with attachments

### Phase 11: Barcode System ✓ COMPLETE
**Goal**: Barcode generation, printing, and scanning for document tracking
**Depends on**: Phase 7
**Research**: Complete (ZXing.Net for barcode generation/reading)
**Plans**: 4/4 complete
- 11-01: Barcode field and auto-generation (Document.Barcode, ECS-YYYY-NNNNNN format) ✓
- 11-02: Barcode service (ZXing.Net, Code 128 generation, label printing) ✓
- 11-03: Barcode API (search endpoint, image generation endpoints) ✓
- 11-04: Desktop UI (barcode search, display, print label dialog) ✓
**Completed**: 2026-02-02
**Key features implemented**:
- Auto-generate unique barcode on document registration (ECS-YYYY-NNNNNN format)
- Code 128 barcode format (industry standard, alphanumeric)
- ZXing.Net with SkiaSharp for cross-platform barcode generation
- Barcode search field in toolbar for instant document retrieval
- Barcode display in document detail panel
- Print Label dialog with preview and save-to-file
- API endpoints for barcode image generation

### Phase 12: Document Viewer ✓ COMPLETE
**Goal**: In-app viewer with annotations and QR codes
**Depends on**: Phase 7
**Research**: Complete ✓
**Plans**: 4/4 complete
- 12-01: Document rendering infrastructure (PDFtoImage, ImageSharp, IDocumentRenderService) ✓
- 12-02: Annotation data model and API (DocumentAnnotation entity, AnnotationsController) ✓
- 12-03: Document viewer UI (DocumentViewerView, page navigation, zoom controls) ✓
- 12-04: Annotation overlay and QR codes (AnnotationCanvas, QrCodeService) ✓
**Completed**: 2026-02-03
**Key features implemented**:
- View PDF, TIFF, and images in-app with page navigation
- PDFtoImage (PDFium-based) for PDF rendering
- ImageSharp for TIFF and image processing
- Zoom controls (50% - 200%)
- Annotation overlay (highlights, notes, rectangles)
- Annotations stored in database (not embedded in PDF)
- AnnotationsController REST API for CRUD operations
- QR code generation with document barcode
- Save QR code as PNG for printing

### Phase 13: Electronic Signatures ✓ COMPLETE
**Goal**: Digital signature workflow with role-based signing
**Depends on**: Phase 9
**Research**: Not needed (drawing-based signatures, database storage)
**Plans**: 4/4 complete
- 13-01: Signature data model (SignatureRole, SignatureStatus, DocumentSignature entity, migration) ✓
- 13-02: Signature service & API (ISignatureService, SignatureService, SignaturesController) ✓
- 13-03: SignaturePadControl (stroke capture, PNG export) ✓
- 13-04: Desktop UI integration (SignaturePanelView, SignDocumentDialog, RejectSignatureDialog) ✓
**Completed**: 2026-02-03
**Key features implemented**:
- Signature roles: Minister, Director General, Department Head, Officer
- Signature requirements with order index for sequential signing
- Signature placement (X, Y, Width, Height, PageNumber)
- SignaturePadControl for handwritten signature capture
- Signature status workflow: Pending → Signed/Rejected
- SignaturePanelView in document detail with summary stats
- SignDocumentDialog for capturing signatures with signer details
- RejectSignatureDialog for declining signatures with reason
- API endpoints for full signature lifecycle management

### Phase 14: Dashboard & Analytics ✓ COMPLETE
**Goal**: At-a-glance status, visual analytics, and alerts
**Depends on**: Phase 9
**Research**: Unlikely (standard charting)
**Plans**: 4/4 complete
- 14-01: Analytics data model and server API (DTOs, AnalyticsService, AnalyticsController) ✓
- 14-02: LiveCharts2 charting library integration ✓
- 14-03: Desktop client analytics service (IAnalyticsService, ApiAnalyticsService) ✓
- 14-04: Dashboard visual charts (pie chart, bar charts) ✓
**Completed**: 2026-02-03
**Key features implemented**:
- AnalyticsService with workflow stage, document type, source entity aggregations
- Processing time metrics from WorkflowTransition table
- LiveCharts2.SkiaSharpView.Avalonia for cross-platform charts
- Dashboard statistics row: Total/This Month/This Week counts
- Pie chart for workflow stage distribution
- Column chart for document types (Incoming/Outgoing/Internal)
- Horizontal bar chart for top source entities
- Graceful degradation when analytics unavailable

### Phase 15: Bilingual UI ✓ COMPLETE
**Goal**: Full Arabic RTL support with language switching
**Depends on**: Phase 7
**Research**: Not needed (standard .NET localization)
**Plans**: 4/4 complete
- 15-01: Localization Infrastructure (ResX files, LocalizationService) ✓
- 15-02: Localize Core Views (MainWindow, DashboardView, DocumentsView) ✓
- 15-03: Localize Dialogs, Panels, Secondary Views ✓
- 15-04: RTL Layout Support and Language Toggle ✓
**Completed**: 2026-02-04
**Key features implemented**:
- ResX-based localization with Resources.resx (English) and Resources.ar.resx (Arabic)
- PublicResXFileCodeGenerator for strongly-typed resource access from XAML
- LocalizationService for runtime language switching with CultureInfo management
- FlowDirection binding on MainWindow for automatic RTL layout
- Language toggle button in sidebar ("عربي" / "English")
- 200+ bilingual string keys across all views
- Symmetric margins/borders for LTR/RTL layout compatibility
- Chart legend positions adjusted for neutral layout

### Phase 16: Archiving ✓ COMPLETE
**Goal**: Formal archive module for closed documents
**Depends on**: Phase 9
**Research**: Not needed (standard patterns)
**Plans**: 4/4 complete
- 16-01: Archive database schema (ArchivedAt, ArchivedBy, ArchiveReason, RetentionPolicyMonths) ✓
- 16-02: Archive service and API (IArchiveService, ArchiveController) ✓
- 16-03: Archive desktop UI (ArchiveView, ArchiveDocumentDialog, sidebar navigation) ✓
- 16-04: Archive localization (English/Arabic strings) ✓
**Completed**: 2026-02-05
**Key features implemented**:
- Archive metadata fields on Document entity
- 60-month default retention policy (Egyptian government standard)
- ArchiveService with archive/unarchive tied to WorkflowStage.Archived
- REST API at /api/archive with JWT authorization
- ArchiveView with statistics, search, and category filter
- ArchiveDocumentDialog for reason and retention policy capture
- Full bilingual support (English/Arabic)

### Phase 17: System Operations ✓ COMPLETE
**Goal**: Production-ready deployment with audit and backups
**Depends on**: Phases 1-16
**Research**: Not needed (standard deployment patterns)
**Plans**: 4/4 complete
- 17-01: Audit trail infrastructure (AuditLog entity, AuditService, migrations) ✓
- 17-02: Audit logging integration (all controllers log actions via AuditService) ✓
- 17-03: Backup system (BackupService, BackupController, localization) ✓
- 17-04: Deployment packaging (Windows service, publish profiles, deployment scripts) ✓
**Completed**: 2026-02-05
**Key features implemented**:
- AuditLog entity with 17 action types tracking all user activity
- AuditService with fire-and-forget logging pattern
- AuditController for querying audit history by entity/user/recent
- BackupService for SQL Server database and file storage backups
- 30-day default backup retention with cleanup
- BackupController API for backup management
- Windows service configuration with Microsoft.Extensions.Hosting.WindowsServices
- Self-contained single-file publish profiles for server and desktop
- PowerShell scripts for service installation/uninstallation
- Production configuration templates for server and client
- Comprehensive deployment documentation

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation | 2/2 | Complete ✓ | 2026-01-16 |
| 2. Database & Storage | 2/2 | Complete ✓ | 2026-01-16 |
| 3. Authentication | 2/2 | Complete ✓ | 2026-01-17 |
| 4. Document Core | 3/3 | Complete ✓ | 2026-01-17 |
| 5. Arabic OCR & Search | 3/3 | Complete ✓ | 2026-01-17 |
| 6. Document Linking | 3/3 | Complete ✓ | 2026-01-19 |
| 7. Server API | 4/4 | Complete ✓ | 2026-01-26 |
| 8. Extended Metadata | 3/3 | Complete ✓ | 2026-01-26 |
| 9. Workflow Engine | 4/4 | Complete ✓ | 2026-02-02 |
| 10. Scanner Integration | 4/4 | Complete ✓ | 2026-02-02 |
| 11. Barcode System | 4/4 | Complete ✓ | 2026-02-02 |
| 12. Document Viewer | 4/4 | Complete ✓ | 2026-02-03 |
| 13. Electronic Signatures | 4/4 | Complete ✓ | 2026-02-03 |
| 14. Dashboard & Analytics | 4/4 | Complete ✓ | 2026-02-03 |
| 15. Bilingual UI | 4/4 | Complete ✓ | 2026-02-04 |
| 16. Archiving | 4/4 | Complete ✓ | 2026-02-05 |
| 17. System Operations | 4/4 | Complete ✓ | 2026-02-05 |
