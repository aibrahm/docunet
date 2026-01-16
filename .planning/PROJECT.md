# ECS FileNet

## What This Is

A local document and correspondence management system for the Egyptian Commercial Service. Replaces IBM FileNet with a modern Windows desktop application that connects to a local server, featuring full Arabic OCR search, ad-hoc document routing, approval workflows, and semantic document linking.

## Core Value

Enable staff to find any document instantly, route correspondence reliably, and track approval status transparently — replacing a "barely working" previous system with something they'll actually use daily.

## Requirements

### Validated

(None yet — ship to validate)

### Active

**Document Management**
- [ ] Store documents with metadata in SQL Server database
- [ ] Support multiple file attachments per document entry
- [ ] Full version history with ability to view/restore previous versions
- [ ] Auto-generated reference numbers (format: XXXX/و or XXXX/ع)
- [ ] Admin-editable document categories (ministries, Prime Minister, government entities, external mail, etc.)

**Search & Discovery**
- [ ] Full-text OCR search in Arabic and English
- [ ] Metadata search (reference number, subject, sender, date, category)
- [ ] Automatic topic extraction from OCR text for semantic linking
- [ ] Parent-child document linking (replies to originals)

**Workflow & Routing**
- [ ] Ad-hoc routing — users manually route documents to reviewers
- [ ] Reviewer actions: Approve, Reject, Route to someone else, Add comments
- [ ] Dashboard showing pending document count on login
- [ ] Track document status through approval chain

**User Interface**
- [ ] Windows desktop application
- [ ] Bilingual UI (Arabic/English switchable)
- [ ] Direct scanner integration (TWAIN/WIA)
- [ ] Drag-and-drop file import
- [ ] Document viewer with annotations
- [ ] QR code generation for printed documents (links back to system)

**Users & Permissions**
- [ ] Windows authentication (use Windows login credentials)
- [ ] Role-based permissions (Admin, Manager, Clerk)
- [ ] User roles determine what actions they can perform

**Analytics & Reporting**
- [ ] Dashboard with visual charts (pending, approved, response times)
- [ ] Document flow analytics

**System Operations**
- [ ] Full audit trail (every view, edit, approval, routing action logged)
- [ ] Automated backups (database and document files)
- [ ] Server component running on designated Windows machine
- [ ] Client apps connect to server over local network

### Out of Scope

- Mobile access — Windows desktop only for v1
- Data migration from element.csv — can import later but starting fresh
- Cloud deployment — purely local network, no internet dependency
- Email integration — no auto-importing from email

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
