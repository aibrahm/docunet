# ECS FileNet

## What This Is

A local document and correspondence management system for the Egyptian Commercial Service (ECS). Manages government correspondence — incoming letters, outgoing responses, and internal memos — with full traceability, barcode tracking, conversation threading (مواضيع), and administrative oversight. Runs on office LAN with browser-based access.

## Core Value

Enable clerks to register, track, and route government correspondence reliably — with barcode stamping, admin review workflows, conversation threading, deadline tracking, and full audit trails — replacing manual paper processes with a system that works on any device with a browser.

## Requirements

See `.planning/REQUIREMENTS.md` for full specification with sequence diagrams and business logic.

### Summary

**Document Flows:**
- Incoming: register -> barcode stamp on page 1 -> print -> admin signs -> re-scan -> record action -> deliver
- Outgoing: log draft (metadata only) -> admin approves -> scan signed letter -> finalize -> mark sent
- Internal: memos within ECS

**Core Features:**
- Barcode drag-to-place on PDF page 1 (interactive)
- Page 1 replacement after admin signs (re-scan)
- Conversation threading via Topics (مواضيع) — auto-created from first letter, replies auto-threaded
- Two link types: "Response To" (single) and "References" (multiple)
- Timeline per document (audit log of all events with OldValue/NewValue)
- Urgency deadlines: Normal 7d, Urgent 5d, VeryUrgent 48h, Custom
- Notifications: automatic overdue + manual reminders
- Filterable reports with Excel/PDF export
- Global search across ref number, barcode, subject, org, sender, topic, date range
- PDF.js inline viewer (no download needed)
- Admin dashboard with overdue alerts

**Classifications:**
- Category: document type (letter, memo, decree) — admin-defined
- Topic (موضوع): conversation thread — auto-created + manual tagging, many-to-many
- Confidentiality: Public, Internal, Confidential, Secret, TopSecret (fixed)

**Users:**
- Admin: approve, modify, delete, manage everything, reports
- Clerk: create, enter data, scan, print. Cannot approve.
- A user can have both roles. Multiple admins possible.

## Context

**Environment:**
- Government office WiFi LAN in Egypt
- One Windows PC (8GB RAM, Intel) acts as server AND workstation
- 3-4 concurrent users via browser
- No cloud, no internet dependency for core operations
- Developer in Canada — remote updates via auto-update mechanism

**Previous System:**
- Used IBM FileNet (or similar) — "barely working"
- Reference numbers like "3211/و" and "5614/ع"
- Physical mail scanned + email PDFs added manually

## Constraints

- **Platform**: Blazor Server — browser clients, single server PC
- **Network**: Local LAN only — no internet/cloud dependencies for core
- **Database**: SQLite with WAL mode (Cache=Shared) — lightweight, no SQL Server needed
- **Storage**: Local file storage on server PC — /data/documents/{year}/
- **Language**: English UI primary, Arabic document reference numbers (و/ص)
- **Authentication**: ASP.NET Identity with cookie auth (local login)
- **Scale**: 3-4 concurrent users
- **Updates**: Auto-update from hosted URL with SHA256 verification
- **Security**: Windows service under dedicated account, NTFS folder permissions
- **Backups**: Daily automated, 30-day retention

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Blazor Server over Avalonia | No installation on clients, update once, mobile access later, lighter on weak PCs | Confirmed |
| SQLite over SQL Server | Simpler, no separate DB server, sufficient for 3-4 users with WAL mode | Confirmed |
| Local file storage | Documents stored as versioned PDFs: {id}_v1.pdf, {id}_v2.pdf | Confirmed |
| ASP.NET Identity | Cookie auth, local login, no Windows auth dependency | Confirmed |
| PDFSharp for PDF manipulation | Open source, page replace + barcode overlay, no iText licensing | Confirmed |
| PDF.js for document viewing | Inline browser preview, no download needed | Confirmed |
| Calendar days for deadlines | Simpler than business days, matches government practice | Confirmed |
| PrimaryTopicId + DocumentTopicTag | Conversation thread (1:1) separate from classification tags (M:N) | Confirmed |
| Reference numbers with year | 0012/و/2026 format, yearly reset, UNIQUE constraint | Confirmed |
| OCR tabled for later | Arabic OCR too unreliable on scans, store raw PDFs | Confirmed |
| ClosedXML for Excel export | Government offices need spreadsheet reports | Confirmed |
| SHA256 update verification | Prevent tampered updates from Canada to Egypt | Confirmed |

---
*Last updated: 2026-03-06 — Major redesign: Avalonia to Blazor, new requirements*
