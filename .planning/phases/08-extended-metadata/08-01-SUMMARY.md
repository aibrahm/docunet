---
phase: 08-extended-metadata
plan: 01
subsystem: database
tags: [ef-core, migration, enums, extended-metadata, source-entity]
requires: []
provides: [extended-metadata-schema, source-entity-table, document-classification]
affects: [08-02, 08-03]
tech-stack:
  added: []
  patterns: [nullable-fk, enum-classification, lookup-table]
key-files:
  created:
    - src/EcsFileNet.Shared/Models/DocumentType.cs
    - src/EcsFileNet.Shared/Models/DocumentSubType.cs
    - src/EcsFileNet.Shared/Models/UrgencyLevel.cs
    - src/EcsFileNet.Shared/Models/ConfidentialityLevel.cs
    - src/EcsFileNet.Shared/Models/SourceEntity.cs
  modified:
    - src/EcsFileNet.Shared/Models/Document.cs
    - src/EcsFileNet.Server/Data/EcsFileNetDbContext.cs
    - src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs
key-decisions:
  - Enums for fixed classification choices (DocumentType, SubType, Urgency, Confidentiality)
  - SourceEntity as lookup table for organizations with soft-delete via IsActive
  - Nullable FK for SourceEntityId (optional relationship)
  - 13 new fields added to Document model
issues-created: []
duration: 10 min
completed: 2026-01-26
---

# Phase 8 Plan 1: Database Schema for Extended Metadata Summary

**Added classification enums, SourceEntity lookup table, and 13 metadata fields to Document model with EF Core migration.**

## Performance

- **Duration:** 10 min
- **Started:** 2026-01-26T13:00:00Z
- **Completed:** 2026-01-26T13:10:00Z
- **Tasks:** 6
- **Files modified:** 8

## Accomplishments

- Created four classification enums (DocumentType, DocumentSubType, UrgencyLevel, ConfidentialityLevel)
- Created SourceEntity lookup model for sender/recipient organizations
- Extended Document model with 13 new metadata fields
- Updated Server and Desktop DbContexts with entity configuration
- Created and applied EF migration

## Task Commits

1. **Task 1: Create classification enums** - `66acb3c` (feat)
2. **Task 2: Create SourceEntity lookup model** - `92814bb` (feat)
3. **Task 3: Extend Document model with 13 metadata fields** - `c5333ee` (feat)
4. **Task 4: Update Server DbContext** - `ed61258` (feat)
5. **Task 5: Update Desktop DbContext** - `02d6284` (feat)
6. **Task 6: Create and apply EF migration** - `9b2b3e9` (feat)

## Files Created/Modified

**Created (5 files):**
- `src/EcsFileNet.Shared/Models/DocumentType.cs` - Incoming/Outgoing/Internal enum
- `src/EcsFileNet.Shared/Models/DocumentSubType.cs` - General/Ministerial/Authority/etc enum
- `src/EcsFileNet.Shared/Models/UrgencyLevel.cs` - Normal/Urgent/Immediate enum
- `src/EcsFileNet.Shared/Models/ConfidentialityLevel.cs` - Public/Internal/Confidential/TopSecret enum
- `src/EcsFileNet.Shared/Models/SourceEntity.cs` - Organization lookup entity

**Modified (3 files):**
- `src/EcsFileNet.Shared/Models/Document.cs` - Added 13 extended metadata fields + navigation property
- `src/EcsFileNet.Server/Data/EcsFileNetDbContext.cs` - SourceEntity DbSet, relationships, indexes
- `src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs` - Mirror of Server configuration

## Extended Metadata Fields Added

| Field | Type | Purpose |
|-------|------|---------|
| DocumentType | enum | Incoming/Outgoing/Internal |
| SubType | enum | Ministerial/Authority/Departmental/etc |
| SourceEntityId | int? | FK to SourceEntity lookup |
| Urgency | enum | Normal/Urgent/Immediate |
| Confidentiality | enum | Public/Internal/Confidential/TopSecret |
| ResponsiblePersonName | string? | Contact name |
| ResponsiblePersonPhone | string? | Contact phone |
| ResponsiblePersonEmail | string? | Contact email |
| RegistrationDate | DateTime? | Official registration date |
| ExpectedCompletionDate | DateTime? | Response deadline |
| ActualCompletionDate | DateTime? | When completed |
| FollowUpDate | DateTime? | Reminder date |
| Notes | string? | Additional instructions |

## Decisions Made

1. **Enums for fixed choices**: DocumentType, DocumentSubType, UrgencyLevel, ConfidentialityLevel
2. **Nullable FK**: SourceEntityId is optional
3. **Indexes added**: DocumentType, Urgency, ExpectedCompletionDate for query performance

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None.

## Next Phase Readiness

Ready for 08-02: Server API updates. Database schema is in place with:
- All enums defined
- SourceEntity lookup table created
- Document model extended
- Migration applied
