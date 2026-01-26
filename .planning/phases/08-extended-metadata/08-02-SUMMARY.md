---
phase: 08-extended-metadata
plan: 02
subsystem: api
tags: [dto, controller, service, extended-metadata, source-entity]
requires: [08-01]
provides: [sourceentity-api, extended-metadata-api]
affects: [08-03, api-clients]
tech-stack:
  added: []
  patterns: [partial-update-dto, soft-delete, denormalized-name]
key-files:
  created:
    - src/EcsFileNet.Shared/DTOs/SourceEntityDto.cs
    - src/EcsFileNet.Shared/DTOs/CreateSourceEntityRequest.cs
    - src/EcsFileNet.Shared/DTOs/UpdateSourceEntityRequest.cs
    - src/EcsFileNet.Server/Services/ISourceEntityService.cs
    - src/EcsFileNet.Server/Services/SourceEntityService.cs
    - src/EcsFileNet.Server/Controllers/SourceEntitiesController.cs
  modified:
    - src/EcsFileNet.Shared/DTOs/DocumentDto.cs
    - src/EcsFileNet.Shared/DTOs/CreateDocumentRequest.cs
    - src/EcsFileNet.Shared/DTOs/UpdateDocumentRequest.cs
    - src/EcsFileNet.Server/Services/DocumentService.cs
    - src/EcsFileNet.Server/Services/SearchService.cs
    - src/EcsFileNet.Server/Program.cs
key-decisions:
  - All new fields in Create/Update requests are optional for backward compatibility
  - SourceEntity delete is soft (sets IsActive = false)
  - SourceEntityName denormalized in DocumentDto for display convenience
issues-created: []
duration: 8 min
completed: 2026-01-26
---

# Phase 8 Plan 2: Server API Extended Metadata Summary

Updated Server API to expose extended metadata fields through DTOs, services, and controllers.

## Accomplishments

### Task 1: Create SourceEntity DTOs
- Created `SourceEntityDto` record for API responses
- Created `CreateSourceEntityRequest` with required Name and optional fields
- Created `UpdateSourceEntityRequest` with all nullable fields for partial updates

### Task 2: Update DocumentDto with extended fields
- Added 14 extended metadata fields to DocumentDto:
  - DocumentType, SubType, SourceEntityId, SourceEntityName (denormalized)
  - Urgency, Confidentiality levels
  - ResponsiblePersonName, ResponsiblePersonPhone, ResponsiblePersonEmail
  - RegistrationDate, ExpectedCompletionDate, ActualCompletionDate, FollowUpDate
  - Notes
- Updated `FromEntity` mapper to include all new fields

### Task 3: Update CreateDocumentRequest
- Added 12 optional extended metadata fields (matching DocumentDto minus ActualCompletionDate)
- All fields optional to maintain backward compatibility with existing API consumers

### Task 4: Update UpdateDocumentRequest
- Added 13 optional extended metadata fields for partial updates
- Includes ActualCompletionDate for marking completion

### Task 5: Create SourceEntityService
- Created `ISourceEntityService` interface with CRUD operations
- Implemented `SourceEntityService`:
  - GetAllAsync: Ordered by DisplayOrder, then Name
  - GetActiveAsync: Filters IsActive = true
  - CreateAsync: Sets timestamps, IsActive = true
  - UpdateAsync: Partial update pattern (only non-null fields)
  - DeleteAsync: Soft delete (sets IsActive = false)

### Task 6: Create SourceEntitiesController
- REST controller at `/api/sourceentities`
- Endpoints:
  - `GET /` - All or active only (activeOnly=true default)
  - `GET /{id}` - Get by ID
  - `POST /` - Create new
  - `PUT /{id}` - Update existing
  - `DELETE /{id}` - Soft delete
- Registered `ISourceEntityService` in DI container

### Task 7: Update DocumentService mappings
- Added `.Include(d => d.SourceEntity)` to all query methods
- Updated `CreateAsync` to map 12 extended fields with sensible defaults
- Updated `UpdateAsync` to handle partial updates for 13 extended fields

### Task 8: Update SearchService to include SourceEntity
- Added `.Include(d => d.SourceEntity)` to FTS search queries
- Added `.Include(d => d.SourceEntity)` to LIKE fallback queries
- Added `.Include(d => d.SourceEntity)` to filtered document queries

## Files Created/Modified

**Created (6 files):**
- `src/EcsFileNet.Shared/DTOs/SourceEntityDto.cs`
- `src/EcsFileNet.Shared/DTOs/CreateSourceEntityRequest.cs`
- `src/EcsFileNet.Shared/DTOs/UpdateSourceEntityRequest.cs`
- `src/EcsFileNet.Server/Services/ISourceEntityService.cs`
- `src/EcsFileNet.Server/Services/SourceEntityService.cs`
- `src/EcsFileNet.Server/Controllers/SourceEntitiesController.cs`

**Modified (6 files):**
- `src/EcsFileNet.Shared/DTOs/DocumentDto.cs` - Added 14 extended fields
- `src/EcsFileNet.Shared/DTOs/CreateDocumentRequest.cs` - Added 12 optional fields
- `src/EcsFileNet.Shared/DTOs/UpdateDocumentRequest.cs` - Added 13 optional fields
- `src/EcsFileNet.Server/Services/DocumentService.cs` - Extended field mappings
- `src/EcsFileNet.Server/Services/SearchService.cs` - SourceEntity includes
- `src/EcsFileNet.Server/Program.cs` - Registered ISourceEntityService

## Decisions Made

1. **Backward compatibility**: All new CreateDocumentRequest fields are optional
2. **Soft delete for SourceEntity**: Delete sets IsActive = false rather than removing record
3. **Denormalized SourceEntityName**: DocumentDto includes SourceEntity.Name for display convenience

## Deviations from Plan

None - plan executed exactly as written.

## API Endpoints Added

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/sourceentities` | Get all source entities (activeOnly query param) |
| GET | `/api/sourceentities/{id}` | Get source entity by ID |
| POST | `/api/sourceentities` | Create new source entity |
| PUT | `/api/sourceentities/{id}` | Update source entity |
| DELETE | `/api/sourceentities/{id}` | Soft delete source entity |

## Commits

1. `6b40f9b` - feat(08-02): create SourceEntity DTOs
2. `c42a2b3` - feat(08-02): update DocumentDto with extended metadata fields
3. `7d35ee8` - feat(08-02): update CreateDocumentRequest with extended metadata
4. `298cf45` - feat(08-02): update UpdateDocumentRequest with extended metadata
5. `a418a47` - feat(08-02): create SourceEntityService
6. `e4d5332` - feat(08-02): create SourceEntitiesController
7. `e4579f3` - feat(08-02): update DocumentService with extended metadata mappings
8. `a36efd3` - feat(08-02): update SearchService to include SourceEntity

## Next Phase Readiness

Ready for 08-03: Desktop UI for extended metadata. All API endpoints are in place:
- GET /api/documents now returns extended metadata fields
- POST/PUT /api/documents accepts extended metadata
- GET /api/sourceentities provides lookup data for dropdowns
