# Phase 9 Plan 1: Workflow Data Model Summary

**Created workflow data model with entities for stages, transitions, assignments, and comments, enabling structured document workflow tracking.**

## Accomplishments

- Created WorkflowStage enum with 10 stages covering full document lifecycle (Draft through Archived, plus Rejected)
- Created WorkflowTransition entity for audit trail of all stage changes
- Created WorkflowAssignment entity for tracking document responsibility with support for multiple active assignments
- Created WorkflowComment entity with WorkflowCommentType enum for approval notes, rejection reasons, and instructions
- Extended Document entity with WorkflowStage property and workflow navigation collections
- Updated both Server and Desktop DbContext with DbSets and fluent configurations
- Created and applied EF Core migration with proper indexes and cascade delete relationships

## Files Created/Modified

### New Files
- `src/EcsFileNet.Shared/Models/WorkflowStage.cs` - Workflow stage enum (10 values)
- `src/EcsFileNet.Shared/Models/WorkflowTransition.cs` - Transition audit entity
- `src/EcsFileNet.Shared/Models/WorkflowAssignment.cs` - Assignment tracking entity
- `src/EcsFileNet.Shared/Models/WorkflowComment.cs` - Comment entity with type enum
- `src/EcsFileNet.Server/Migrations/20260202231849_AddWorkflowEntities.cs` - EF Core migration
- `src/EcsFileNet.Server/Migrations/20260202231849_AddWorkflowEntities.Designer.cs` - Migration designer

### Modified Files
- `src/EcsFileNet.Shared/Models/DocumentStatus.cs` - Marked as [Obsolete]
- `src/EcsFileNet.Shared/Models/Document.cs` - Added WorkflowStage and navigation properties
- `src/EcsFileNet.Server/Data/EcsFileNetDbContext.cs` - Added DbSets and configurations
- `src/EcsFileNet.Desktop/Data/EcsFileNetDbContext.cs` - Added DbSets and configurations

## Decisions Made

1. **WorkflowStage as enum**: Stages are fixed and known, so enum is simpler than entity
2. **Separate transition/assignment/comment entities**: Enables clean audit trail and flexible queries
3. **Both username and display name stored**: Ensures audit trail readability without joins
4. **IsActive flag for assignments**: Allows tracking historical assignments while filtering active ones
5. **Multiple active assignments allowed**: Supports review committees and parallel approvers
6. **Cascade delete**: Workflow data tied to document lifecycle
7. **Composite index on (AssignedToUsername, IsActive)**: Optimizes "my active assignments" queries
8. **DocumentStatus marked obsolete**: Guides migration to WorkflowStage without breaking existing code

## Issues Encountered

- Pre-existing build error in Desktop project (missing NavigateBackMessage in OcrViewModel) - not related to this plan
- Server project builds successfully with only expected obsolete warnings

## Database Schema

```
Documents
  + WorkflowStage (int, default 0)

WorkflowTransitions
  - Id (uniqueidentifier, PK)
  - DocumentId (uniqueidentifier, FK, IX)
  - FromStage (int)
  - ToStage (int)
  - ActorUsername (nvarchar(256))
  - ActorDisplayName (nvarchar(256))
  - TransitionedAt (datetime2, IX)
  - Comment (nvarchar(2000), nullable)

WorkflowAssignments
  - Id (uniqueidentifier, PK)
  - DocumentId (uniqueidentifier, FK, IX)
  - AssignedToUsername (nvarchar(256), IX with IsActive)
  - AssignedToDisplayName (nvarchar(256))
  - Stage (int)
  - AssignmentNotes (nvarchar(1000), nullable)
  - AssignedByUsername (nvarchar(256))
  - AssignedByDisplayName (nvarchar(256))
  - AssignedAt (datetime2)
  - CompletedAt (datetime2, nullable)
  - IsActive (bit)

WorkflowComments
  - Id (uniqueidentifier, PK)
  - DocumentId (uniqueidentifier, FK, IX)
  - Content (nvarchar(4000))
  - CommentType (int)
  - AtStage (int)
  - AuthorUsername (nvarchar(256))
  - AuthorDisplayName (nvarchar(256))
  - CreatedAt (datetime2, IX)
```

## Next Phase Readiness

- Ready for 09-02 (Workflow Service & API) - entities and database schema in place
- Workflow service can build on these entities for stage transitions and assignment logic
- API can use DbContext to query and mutate workflow state
