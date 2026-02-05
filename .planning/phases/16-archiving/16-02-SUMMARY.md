# Phase 16-02: Archive Service and API Summary

## Objective
Create archive service layer and REST API for archiving documents, querying archived documents, and managing retention policies.

## Tasks Completed

### Task 1: Create Archive DTOs
**Status:** Complete

Created request/response DTOs for archive operations:

**ArchiveDocumentRequest.cs:**
```csharp
public record ArchiveDocumentRequest(
    string? Reason,
    int? RetentionPolicyMonths = null  // null = use default 60
);
```

**ArchivedDocumentDto.cs:**
- Archive-specific view with minimal payload
- Includes retention policy info and counts
- Static `FromEntity()` mapper method

**ArchiveStatisticsDto.cs:**
```csharp
public record ArchiveStatisticsDto(
    int TotalArchived,
    int ArchivedThisMonth,
    int ArchivedThisYear,
    int NearingRetentionExpiry
);
```

### Task 2: Create IArchiveService and ArchiveService
**Status:** Complete

Created archive service interface and implementation:

**IArchiveService.cs:**
- `ArchiveAsync`: Archive document with reason and retention policy
- `UnarchiveAsync`: Restore document to Completed stage
- `GetArchivedDocumentsAsync`: Query with search/filter
- `GetArchivedDocumentAsync`: Get single by ID
- `GetDocumentsNearingRetentionExpiryAsync`: Find expiring documents
- `GetArchiveStatisticsAsync`: Get statistics summary

**ArchiveService.cs:**
- Validates document is in Completed stage before archiving
- Validates document is in Archived stage before unarchiving
- Sets archive metadata (ArchivedAt, ArchivedBy, ArchivedByDisplayName, ArchiveReason, RetentionPolicyMonths)
- Creates WorkflowTransition records for audit trail
- Deactivates active workflow assignments on archive
- Clears archive metadata on unarchive
- Supports text search on Subject/ReferenceNumber/Barcode
- Calculates retention expiry using in-memory filtering (computed property)

Registered in Program.cs DI container.

### Task 3: Create ArchiveController
**Status:** Complete

Created REST API controller with 6 endpoints:

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/archive/{id}` | POST | Archive a document |
| `/api/archive/{id}` | DELETE | Unarchive (restore) a document |
| `/api/archive` | GET | List archived documents (?search=&categoryId=) |
| `/api/archive/{id}` | GET | Get single archived document |
| `/api/archive/expiring` | GET | Get documents nearing retention expiry (?days=30) |
| `/api/archive/statistics` | GET | Get archive statistics |

Extracts user info from JWT claims (same pattern as WorkflowController).

## Verification Results

| Check | Status |
|-------|--------|
| `dotnet build src/EcsFileNet.Server` | Pass (0 errors) |
| `dotnet build src/EcsFileNet.Shared` | Pass (0 errors) |
| ArchiveService registered in DI | Pass |
| Swagger UI shows /api/archive endpoints | Ready |

## Files Created

1. `/src/EcsFileNet.Shared/DTOs/ArchiveDocumentRequest.cs` - Archive request DTO
2. `/src/EcsFileNet.Shared/DTOs/ArchivedDocumentDto.cs` - Archived document DTO
3. `/src/EcsFileNet.Shared/DTOs/ArchiveStatisticsDto.cs` - Statistics DTO
4. `/src/EcsFileNet.Server/Services/IArchiveService.cs` - Service interface
5. `/src/EcsFileNet.Server/Services/ArchiveService.cs` - Service implementation

## Files Modified

1. `/src/EcsFileNet.Server/Program.cs` - Added ArchiveService DI registration
2. `/src/EcsFileNet.Server/Controllers/ArchiveController.cs` - New controller

## Technical Notes

- Archive/unarchive operations create WorkflowTransition records for full audit trail
- RetentionExpiryDate is computed in-memory since it's a C# computed property
- Default retention policy is 60 months (5 years) per Egyptian government standards
- Search supports Subject, ReferenceNumber, and Barcode fields
- All endpoints require JWT authentication

## Deviations
None

## Issues
None
