# ECS FileNet

## What This Is

A local document and correspondence management system for the Egyptian Commercial Service. Replaces IBM FileNet with a modern Windows desktop application that connects to a local server, featuring full Arabic OCR search, ad-hoc document routing, approval workflows, and semantic document linking.

## Core Value

Enable staff to find any document instantly, route correspondence reliably, and track approval status transparently — replacing a "barely working" previous system with something they'll actually use daily.

## Requirements

### Validated

(None yet — ship to validate)

### Active

**Document Types & Classification**
- [ ] Support document types: Incoming, Outgoing, Internal correspondence
- [ ] Sub-types: Ministerial letters, general authority letters, departmental correspondence, internal circulars, signed decisions, notes/instructions
- [ ] Classification by source entity (Ministry, Authority, Department)
- [ ] Urgency levels: Normal, Urgent, Immediate
- [ ] Confidentiality levels: Public, Internal, Confidential, Top Secret

**Document Metadata**
- [ ] Store documents with metadata in SQL Server database
- [ ] Core fields: Subject/title, description, document type, source entity
- [ ] Registration: Internal number, external number, barcode (auto-generated)
- [ ] Dates: Receipt date, registration date, expected completion, actual completion, follow-up date
- [ ] Responsible person: Name, phone, email per document
- [ ] Support multiple file attachments per document entry
- [ ] Full version history with ability to view/restore previous versions
- [ ] Auto-generated reference numbers (format: XXXX/و or XXXX/ع)
- [ ] Admin-editable document categories

**Barcode System**
- [ ] Generate unique barcode for each document upon registration
- [ ] Barcode corresponds to internal document number
- [ ] Print barcode labels for physical documents
- [ ] Scan barcodes via dedicated scanners or mobile cameras
- [ ] Instant document retrieval by barcode scan

**Search & Discovery**
- [ ] Full-text OCR search in Arabic and English
- [ ] Metadata search (reference number, subject, sender, date, category)
- [ ] Search by barcode
- [ ] Search by urgency, confidentiality, responsible person
- [ ] Automatic topic extraction from OCR text for semantic linking
- [ ] Parent-child document linking (replies to originals)
- [ ] Link related documents in same case/topic thread

**Workflow Engine**
- [ ] Structured workflow stages: Draft → Review → Approval → Instructions → Execution → Archived
- [ ] Stage assignment to responsible users
- [ ] Role-based actions per stage
- [ ] Explicit transition approval required
- [ ] Timestamp and actor recording for all transitions
- [ ] Ad-hoc routing — users manually route documents to reviewers
- [ ] Reviewer actions: Approve, Reject, Route to someone else, Add comments
- [ ] Track document status through approval chain
- [ ] Deadline tracking with overdue flags
- [ ] Follow-up reminders

**Electronic Signatures**
- [ ] Define signature requirement per document
- [ ] Signature roles: Minister, Director General, Department Head, Officer
- [ ] Signature placement: First page only or all pages
- [ ] Signature metadata: Name, email, phone, notes/instructions
- [ ] Signature routing workflow

**Digitization & OCR**
- [ ] Direct scanner integration (TWAIN/WIA)
- [ ] Mobile phone camera scanning
- [ ] Multi-page and batch scanning
- [ ] Quality presets (low/medium/high)
- [ ] Language selection for OCR (Arabic/English)
- [ ] Auto OCR extraction for search and indexing
- [ ] Drag-and-drop file import

**User Interface**
- [ ] Windows desktop application
- [ ] Bilingual UI (Arabic/English switchable) with full RTL support
- [ ] Document viewer with annotations
- [ ] QR code generation for printed documents (links back to system)
- [ ] Dashboard showing pending document count on login

**Users & Permissions**
- [ ] Windows authentication (use Windows login credentials)
- [ ] Roles: Registrar, Reviewer, Approver, Instruction Issuer, Executor, Administrator
- [ ] Permissions per role: Edit metadata, move workflow stages, sign, archive, view confidential
- [ ] User roles determine what actions they can perform

**Analytics & Reporting**
- [ ] Dashboard with visual charts (pending, approved, response times)
- [ ] Document flow analytics
- [ ] Overdue document alerts

**Archiving**
- [ ] Closed documents sent to electronic archive
- [ ] Archive preserves: All metadata, attachments, OCR text, signature logs, workflow history

**System Operations**
- [ ] Full audit trail (every view, edit, approval, routing, signature, archive action logged)
- [ ] Automated backups (database and document files)
- [ ] Server component running on designated Windows machine
- [ ] Client apps connect to server over local network

### Phase 2 (Future)

- [ ] Email integration — auto-register incoming emails as documents
- [ ] Automatic SLA rules per urgency level
- [ ] Decision-tree automation for routing
- [ ] Mobile workflow support

### Out of Scope (v1)

- Mobile-only workflow — Windows desktop primary for v1
- Data migration from element.csv — can import later but starting fresh
- Cloud deployment — purely local network, no internet dependency
- External portal for third parties

## Context

**Previous System:**
- Used IBM FileNet (or similar)
- "Barely working" — slow search, clunky UI, broken workflows
- Produced ELEMENT.csv export with ~68 records (sample from Access database)
- Documents stored as TIF scans with Arabic content

**Data Structure (from existing system):**
- Documents have owner, group, creation date, version info
- ~30 custom indexed attributes (E_INA01-E_INA33) for metadata
- Categories include: ministries (الوزارات), Prime Minister (رئيس مجلس الوزراء), government entities (جهات تابعة), external mail (بريد من الخارج)
- Reference numbers like "3211/و" and "5614/ع"
- Approval comments stored (e.g., "اوافق" = I approve)
- Routing assignments to specific reviewers

**Environment:**
- Windows machines on local network
- One designated server machine
- Shared network folder for document storage
- SQL Server available for database
- 15+ simultaneous users expected
- Physical mail scanned + email PDFs added manually

## Constraints

- **Platform**: Windows only — desktop application for clients, Windows server for backend
- **Network**: Local LAN only — no internet/cloud dependencies
- **Database**: SQL Server — already available on network
- **Storage**: Shared network folder — documents stored separately from database
- **Language**: Full Arabic support required — RTL UI, Arabic OCR, Arabic text search
- **Authentication**: Windows credentials — no separate user management
- **Scale**: 15+ concurrent users

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Desktop app vs web app | User preference + offline requirement + scanner integration | — Pending |
| SQL Server for database | Already available on network, familiar to IT | — Pending |
| Shared folder for documents | Simpler than embedded storage, easy backups | — Pending |
| Windows auth | No separate credentials, reduces friction | — Pending |
| Start fresh (no migration) | Clean start, can import later if needed | — Pending |

---
*Last updated: 2026-01-16 after initialization*
