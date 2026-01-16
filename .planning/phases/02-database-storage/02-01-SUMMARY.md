---
phase: 02-database-storage
plan: 01
subsystem: data
tags: [efcore, sqlserver, models, dbcontext]

# Dependency graph
requires:
  - phase: 01-foundation
    provides: .NET 8 solution with Avalonia project
provides:
  - EF Core 8.0.11 packages configured
  - EcsFileNetDbContext with SQL Server support
  - Domain models: Document, DocumentVersion, Attachment, Category
  - Fluent configuration with indexes and relationships
affects: [02-02-migrations, 03-document-service]

# Tech tracking
tech-stack:
  added: [Microsoft.EntityFrameworkCore.SqlServer 8.0.11, Microsoft.EntityFrameworkCore.Design 8.0.11, Microsoft.EntityFrameworkCore.Tools 8.0.11]
  patterns: [Fluent API configuration, DbSet properties, Cascade/Restrict delete behaviors]

key-files:
  created:
    - src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs
    - src/EcsFileNet.Desktop/Models/Document.cs
    - src/EcsFileNet.Desktop/Models/DocumentVersion.cs
    - src/EcsFileNet.Desktop/Models/Attachment.cs
    - src/EcsFileNet.Desktop/Models/Category.cs
    - src/EcsFileNet.Desktop/Models/DocumentStatus.cs
  modified:
    - src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj
    - .gitignore

key-decisions:
  - "Used EF Core 8.0.11 to match .NET 8 LTS target framework"
  - "Guid PKs for Document, DocumentVersion, Attachment for distributed-friendly IDs"
  - "Int PK for Category (stable, admin-managed entity)"
  - "Self-referencing FK on Document for reply chains (ParentDocumentId)"
  - "Cascade delete for versions/attachments, Restrict for categories"
  - "nvarchar(max) for Content field to support large OCR text"

patterns-established:
  - "Model pattern: XML doc comments, navigation properties, required defaults"
  - "DbContext pattern: DbSet<T> => Set<T>() accessor for null safety"
  - "Fluent configuration: All entity configurations in OnModelCreating"

issues-created: []

# Metrics
duration: 8min
completed: 2026-01-16
---

# Plan 02-01: EF Core Setup and Domain Models Summary

**EF Core 8.0.11 with SQL Server configured, domain models for Document, DocumentVersion, Attachment, and Category created**

## Performance

- **Duration:** 8 min
- **Started:** 2026-01-16T17:43:00Z
- **Completed:** 2026-01-16T17:51:00Z
- **Tasks:** 2
- **Files modified:** 8

## Accomplishments

- Added EF Core 8.0.11 packages (SqlServer, Design, Tools) to project
- Created EcsFileNetDbContext with DbContextOptions constructor
- Created 4 domain models with proper relationships and navigation properties
- Configured comprehensive fluent API settings in OnModelCreating
- Established indexes for efficient querying (ReferenceNumber unique, CategoryId, ParentDocumentId)
- Configured delete behaviors (Cascade for child entities, Restrict for Category)

## Task Commits

Each task was committed atomically:

1. **Task 1: Add EF Core packages and create DbContext** - `3677e29` (feat)
2. **Task 2: Create domain models for document management** - `1c5fe47` (feat)

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs` - DbContext with DbSets and fluent configuration
- `src/EcsFileNet.Desktop/Models/Document.cs` - Main document entity with metadata fields
- `src/EcsFileNet.Desktop/Models/DocumentVersion.cs` - Version history for document files
- `src/EcsFileNet.Desktop/Models/Attachment.cs` - Additional file attachments
- `src/EcsFileNet.Desktop/Models/Category.cs` - Document categorization
- `src/EcsFileNet.Desktop/Models/DocumentStatus.cs` - Enum for workflow status

**Modified:**
- `src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj` - Added EF Core package references
- `.gitignore` - Fixed to allow src/**/Data/ folders (was blocking EF Core Data folder)

## Model Structure

### Document
- Guid Id (PK)
- ReferenceNumber (unique, format: XXXX/و or XXXX/ع)
- Subject, Content (OCR text), Sender
- CategoryId (FK), ParentDocumentId (self-referencing FK)
- Status (enum: Draft, Active, Archived)
- CreatedAt/By, UpdatedAt/By, ReceivedDate

### DocumentVersion
- Guid Id (PK), DocumentId (FK)
- VersionNumber, FilePath, FileSize, MimeType, OriginalFileName
- CreatedAt/By

### Attachment
- Guid Id (PK), DocumentId (FK)
- FilePath, FileSize, MimeType, OriginalFileName, Description
- CreatedAt/By

### Category
- Int Id (PK)
- Name (Arabic), NameEn (English)
- IsActive, CreatedAt, UpdatedAt

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug Fix] Added missing System using statements to models**
- **Found during:** Task 2 (build verification)
- **Issue:** Models used Guid, DateTime, ICollection without importing System namespace
- **Fix:** Added `using System;` and `using System.Collections.Generic;` to model files
- **Files modified:** Category.cs, Document.cs, DocumentVersion.cs, Attachment.cs
- **Committed in:** 1c5fe47 (Task 2 commit)

**2. [Rule 1 - Bug Fix] Fixed .gitignore blocking Data folder**
- **Found during:** Task 1 (staging files)
- **Issue:** `data/` pattern in .gitignore was blocking src/**/Data/ EF Core folder
- **Fix:** Changed to `/data/` (root only) and added `!/src/**/Data/` exception
- **Files modified:** .gitignore
- **Committed in:** 3677e29 (Task 1 commit)

**3. [Enhancement] Added DocumentStatus enum**
- **Reason:** Plan specified Status field as enum but didn't explicitly list enum file
- **Action:** Created DocumentStatus.cs with Draft, Active, Archived values
- **Committed in:** 1c5fe47 (Task 2 commit)

---

**Total deviations:** 2 auto-fixed bugs, 1 minor enhancement (enum file)
**Impact on plan:** No scope creep; all fixes were necessary for build success

## Issues Encountered

- None blocking

## Verification Checklist

- [x] `dotnet build` succeeds without errors
- [x] EF Core packages at version 8.0.11 (compatible with .NET 8)
- [x] DbContext has DbSets for Document, DocumentVersion, Attachment, Category
- [x] Models have fluent configuration in OnModelCreating
- [x] Navigation properties defined for all relationships
- [x] Unique index on ReferenceNumber
- [x] Indexes on CategoryId and ParentDocumentId
- [x] Cascade delete for versions/attachments, Restrict for Category

## Next Steps

- Plan 02-02: Create initial database migration
- Plan 02-03: Configure connection string and database initialization

---
*Phase: 02-database-storage*
*Plan: 01*
*Completed: 2026-01-16*
