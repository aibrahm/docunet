---
phase: 02-database-storage
plan: 02
subsystem: data
tags: [efcore, migrations, filestorage, di]

# Dependency graph
requires:
  - phase: 02-01
    provides: EF Core DbContext and domain models
provides:
  - Database schema applied to SQL Server
  - File storage service for documents and attachments
  - Dependency injection container configured
  - ServiceLocator pattern for ViewModel access
affects: [03-document-service, 04-ui-document-list]

# Tech tracking
tech-stack:
  added: [Microsoft.Extensions.DependencyInjection 8.0.1, Microsoft.Extensions.Options.ConfigurationExtensions 8.0.0]
  patterns: [ServiceLocator pattern, IOptions<T> configuration, Design-time DbContext factory]

key-files:
  created:
    - src/EcsFileNet.Desktop/Data/DesignTimeDbContextFactory.cs
    - src/EcsFileNet.Desktop/Migrations/20260116230958_InitialCreate.cs
    - src/EcsFileNet.Desktop/Migrations/20260116230958_InitialCreate.Designer.cs
    - src/EcsFileNet.Desktop/Migrations/EcsFileNetDbContextModelSnapshot.cs
    - src/EcsFileNet.Desktop/Services/IFileStorageService.cs
    - src/EcsFileNet.Desktop/Services/FileStorageService.cs
    - src/EcsFileNet.Desktop/Services/StorageOptions.cs
    - src/EcsFileNet.Desktop/Services/ServiceLocator.cs
  modified:
    - src/EcsFileNet.Desktop/appsettings.json
    - src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj
    - src/EcsFileNet.Desktop/App.axaml.cs

key-decisions:
  - "dotnet-ef CLI installed globally for migration management"
  - "DesignTimeDbContextFactory pattern for migrations without running app"
  - "ServiceLocator pattern for Avalonia ViewModel service access"
  - "IOptions<StorageOptions> for typed configuration binding"
  - "File paths stored as relative paths in database for portability"

patterns-established:
  - "Migration pattern: DesignTimeDbContextFactory for CLI tooling"
  - "Service pattern: Interface + Implementation + Options class trio"
  - "DI pattern: ServiceLocator for ViewModels, constructor injection available"
  - "Config pattern: appsettings.json sections bound to Options classes"

issues-created: []

# Metrics
duration: 15min
completed: 2026-01-16
---

# Plan 02-02: Migrations, File Storage & DI Summary

**Database migrations applied, file storage service implemented, dependency injection configured**

## Performance

- **Duration:** 15 min
- **Started:** 2026-01-16T23:03:00Z
- **Completed:** 2026-01-16T23:18:00Z
- **Tasks:** 3
- **Files modified:** 11

## Accomplishments

- Created DesignTimeDbContextFactory for EF Core CLI migration support
- Generated and applied InitialCreate migration to SQL Server
- Verified database tables: Documents, DocumentVersions, Attachments, Categories
- Implemented IFileStorageService interface and FileStorageService
- Added Storage configuration section to appsettings.json
- Created StorageOptions class for typed configuration
- Configured DI container in App.axaml.cs with DbContext and services
- Created ServiceLocator for ViewModel service access

## Task Commits

Each task was committed atomically:

1. **Task 1: Create and apply initial database migration** - `8a9f430` (feat)
2. **Task 2: Implement file storage service** - `0c70fa7` (feat)
3. **Task 3: Configure dependency injection** - `752cbf2` (feat)

## Files Created/Modified

**Created:**
- `src/EcsFileNet.Desktop/Data/DesignTimeDbContextFactory.cs` - Design-time factory for migrations
- `src/EcsFileNet.Desktop/Migrations/` - EF Core migration files
- `src/EcsFileNet.Desktop/Services/IFileStorageService.cs` - File storage interface
- `src/EcsFileNet.Desktop/Services/FileStorageService.cs` - File storage implementation
- `src/EcsFileNet.Desktop/Services/StorageOptions.cs` - Storage configuration options
- `src/EcsFileNet.Desktop/Services/ServiceLocator.cs` - Service locator for ViewModels

**Modified:**
- `src/EcsFileNet.Desktop/appsettings.json` - Added Storage section
- `src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj` - Added DI packages
- `src/EcsFileNet.Desktop/App.axaml.cs` - DI configuration

## Database Schema

Tables created in SQL Server:
- **Documents** - Main document entity with metadata
- **DocumentVersions** - Version history for document files
- **Attachments** - Additional files attached to documents
- **Categories** - Document classification
- **__EFMigrationsHistory** - EF Core migration tracking

## File Storage Structure

```
{BasePath}/
├── Documents/
│   └── {documentId}/
│       └── {versionNumber}_{originalFileName}
└── Attachments/
    └── {documentId}/
        └── {attachmentId}_{originalFileName}
```

## DI Container Services

| Service | Lifetime | Description |
|---------|----------|-------------|
| IConfiguration | Singleton | Application configuration |
| EcsFileNetDbContext | Scoped | Database context |
| IFileStorageService | Singleton | File storage operations |
| StorageOptions | Options | Storage configuration |

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug Fix] Added missing using statements to DesignTimeDbContextFactory**
- **Found during:** Task 1 (build verification)
- **Issue:** `Directory` and `InvalidOperationException` types not found
- **Fix:** Added `using System;` and `using System.IO;`
- **Committed in:** 8a9f430 (Task 1 commit)

**2. [Rule 3 - Blocker] Installed dotnet-ef CLI tool**
- **Found during:** Task 1 (migration creation)
- **Issue:** dotnet-ef command not found
- **Fix:** Ran `dotnet tool install --global dotnet-ef`
- **Impact:** Required for migration creation and updates

---

**Total deviations:** 2 auto-fixed (1 bug, 1 blocker)
**Impact on plan:** No scope creep; all fixes were necessary for task completion

## Issues Encountered

- None blocking

## Verification Checklist

- [x] Docker SQL Server running (healthy)
- [x] `dotnet ef database update` succeeded
- [x] Database has tables: Documents, DocumentVersions, Attachments, Categories
- [x] `dotnet build` succeeds
- [x] DI container configured with all services
- [x] Storage configuration available via IOptions<StorageOptions>

## Next Steps

- Phase 2 complete
- Ready for Phase 3 (Authentication) or Document Service implementation

---
*Phase: 02-database-storage*
*Plan: 02*
*Completed: 2026-01-16*
