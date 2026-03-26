# Changelog

## [1.0.0] - 2026-03-26

### Added
- **Incoming document workflow**: Register → barcode stamp → print → admin signs → re-scan → record action → deliver
- **Outgoing document workflow**: Draft → admin review → approve/reject → upload signed → send
- **Internal document workflow**: Same as outgoing
- **Barcode system**: Code 128 barcode label generation with drag-and-drop PDF stamping, resizable overlay
- **Document search**: Search across reference numbers, subjects, barcodes, and organizations
- **Filters**: Status, category, urgency, direction, and date range filters on documents list
- **Topics (مواضيع)**: Many-to-many document tagging with auto-creation from subject
- **Document linking**: "Response To" (single) and "References" (multiple) relationships
- **PDF viewer**: Full viewer modal with print page 1, replace page 1, download
- **User management**: Admin and Clerk roles with create/edit/deactivate
- **Confidentiality levels**: Public, Internal, Confidential, Secret, Top Secret
- **Urgency tracking**: Normal (7d), Urgent (5d), Very Urgent (48h), Custom deadlines
- **Activity timeline**: Full audit trail per document
- **Soft delete**: Documents soft-deleted with global query filter
- **Auto-backup**: SQLite database backed up on every startup (last 7 kept)
- **Health check**: GET /health endpoint
- **Production config**: Kestrel limits (50MB uploads), 0.0.0.0:5050 binding
- **Deployment**: DEPLOYMENT.md guide, setup.ps1 PowerShell script, GitHub Actions CI

### Design
- Bureaucratic Monolith design system: sharp corners, solid badges, dark navy accent
- Quano brand font for DOCUNET logo
- Inter body, Plus Jakarta Sans headings, IBM Plex Mono for reference numbers
- Stitch-informed layout: metadata left, PDF right on document detail
