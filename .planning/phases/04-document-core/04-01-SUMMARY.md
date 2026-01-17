---
phase: 04-document-core
plan: 01
subsystem: document-service
tags: [crud, service-layer, reference-numbers, version-management, attachments]

# Dependency graph
requires:
  - phase: 02-database-storage
    provides: EF Core DbContext, IFileStorageService
  - phase: 03-authentication
    provides: IAuthenticationService for CreatedBy/UpdatedBy tracking
provides:
  - IDocumentService interface for document operations
  - DocumentService implementation with full CRUD
  - Reference number generation (XXXX/و or XXXX/ص)
  - Version and attachment management
affects: [04-02-document-ui, 05-search, 07-workflow]

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Request DTOs: CreateDocumentRequest and UpdateDocumentRequest records"
    - "Nullable fields for partial updates in UpdateDocumentRequest"
    - "MIME type detection from file extensions"
    - "Reference number with Arabic suffix (و for outgoing, ص for incoming)"

key-files:
  created:
    - src/EcsFileNet.Desktop/Services/IDocumentService.cs
    - src/EcsFileNet.Desktop/Services/DocumentService.cs
  modified:
    - src/EcsFileNet.Desktop/App.axaml.cs

key-decisions:
  - "Scoped lifetime for DocumentService (matches DbContext)"
  - "Reference numbers use Arabic suffixes: و (waw) for outgoing, ص (sad) for incoming"
  - "Version numbers auto-increment from max existing version"
  - "Files deleted before DB records to ensure no orphaned files"
  - "AsNoTracking() for all read-only queries"

patterns-established:
  - "Service pattern: Interface with DTOs for Create/Update requests"
  - "Reference number format: sequential number + Arabic suffix (1/و, 2/و, etc.)"
  - "MIME type detection via file extension mapping"

issues-created: []

# Metrics
duration: 8min
completed: 2026-01-17
---

# Plan 04-01: Document Service Summary

**Created IDocumentService interface and DocumentService implementation for document CRUD operations**

## Performance

- **Duration:** 8 min
- **Started:** 2026-01-17T07:25:00Z
- **Completed:** 2026-01-17T07:33:00Z
- **Tasks:** 3
- **Files modified:** 3

## Accomplishments

- Created IDocumentService interface with full CRUD method signatures
- Implemented CreateDocumentRequest and UpdateDocumentRequest DTOs using C# records
- Built DocumentService with all interface methods implemented
- Added reference number generation with Arabic suffix support
- Implemented version management with auto-increment version numbers
- Added attachment handling with file storage coordination
- Registered DocumentService as scoped service in DI container
- Added MIME type detection for common document formats

## Task Commits

Each task was committed atomically:

1. **Task 1: Create IDocumentService interface** - `bafaed3` (feat)
2. **Task 2: Implement DocumentService with CRUD** - `140b550` (feat)
3. **Task 3: Register DocumentService in DI** - `724a6aa` (chore)

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Desktop/Services/IDocumentService.cs` - Service interface with DTOs
- `src/EcsFileNet.Desktop/Services/DocumentService.cs` - Full implementation

**Modified:**
- `src/EcsFileNet.Desktop/App.axaml.cs` - Added scoped IDocumentService registration

## Service API

### Query Operations
| Method | Description |
|--------|-------------|
| `GetAllAsync()` | Get all documents with Category, ordered by CreatedAt desc |
| `SearchAsync(query, categoryId, status)` | Filter documents by subject text, category, status |
| `GetByIdAsync(id)` | Get single document with Category, Versions, Attachments |
| `GetByParentIdAsync(parentId)` | Get child documents (replies) |

### Command Operations
| Method | Description |
|--------|-------------|
| `CreateAsync(request)` | Create document with auto-generated reference number |
| `UpdateAsync(id, request)` | Update document (partial update, only non-null fields) |
| `DeleteAsync(id)` | Delete document and all associated files |

### Version Management
| Method | Description |
|--------|-------------|
| `AddVersionAsync(documentId, content, fileName)` | Add new version (auto-increment number) |
| `GetVersionsAsync(documentId)` | Get all versions ordered by version number |

### Attachment Management
| Method | Description |
|--------|-------------|
| `AddAttachmentAsync(documentId, content, fileName, description)` | Add attachment |
| `DeleteAttachmentAsync(attachmentId)` | Delete attachment and file |

### Reference Number
| Method | Description |
|--------|-------------|
| `GenerateReferenceNumberAsync(isOutgoing)` | Generate XXXX/و (outgoing) or XXXX/ص (incoming) |

## Reference Number Format

- **Outgoing documents:** `{sequence}/و` (e.g., "1/و", "2/و", "3/و")
- **Incoming documents:** `{sequence}/ص` (e.g., "1/ص", "2/ص", "3/ص")
- Sequence numbers are global and auto-increment per suffix type

## DI Registration

```csharp
// Scoped lifetime (matches DbContext)
services.AddScoped<IDocumentService, DocumentService>();
```

Usage via ServiceLocator:
```csharp
var documentService = ServiceLocator.GetService<IDocumentService>();
```

## Decisions Made

1. **Scoped lifetime** - DocumentService depends on scoped DbContext, so it must also be scoped
2. **Arabic suffixes** - Using و (waw) for outgoing and ص (sad) for incoming per project requirements
3. **File deletion order** - Delete files before DB records to prevent orphaned files
4. **Partial updates** - UpdateDocumentRequest uses nullable fields, only non-null values are applied

## Deviations from Plan

None - plan executed exactly as written

## Issues Encountered

None

## Verification Checklist

- [x] `dotnet build` succeeds without errors
- [x] IDocumentService interface has all CRUD methods
- [x] DocumentService implements all methods
- [x] Reference number generation works (XXXX/و or XXXX/ص format)
- [x] Service registered in DI container
- [x] App starts without DI resolution errors

## Next Steps

- Phase 04 Plan 02: Document list UI with search and filtering
- Phase 05: Arabic OCR and full-text search integration

---
*Phase: 04-document-core*
*Plan: 01*
*Completed: 2026-01-17*
