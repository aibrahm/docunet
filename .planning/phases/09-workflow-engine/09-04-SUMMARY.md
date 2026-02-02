# Phase 9 Plan 4: Deadline Tracking & Reminders Summary

**Implemented deadline tracking with overdue detection, follow-up reminders, and a dashboard with summary cards and alert lists.**

## Accomplishments

- Created DTOs for deadline alerts (DeadlineAlertDto, DeadlineSummaryDto)
- Implemented server-side DeadlineService with deadline query logic
- Created DeadlineController with REST endpoints for deadline data
- Built client-side ApiDeadlineService for API communication
- Enhanced DashboardViewModel with deadline summary properties and LoadAsync command
- Redesigned DashboardView with color-coded summary cards and alert list
- Created AlertTypeToColorConverter for dynamic badge coloring
- Registered deadline services in both Server and Desktop DI containers
- Dashboard auto-loads deadline data when view becomes visible

## API Endpoints Added

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/deadline/summary | Dashboard summary with counts and top alerts |
| GET | /api/deadline/overdue | Documents past expected completion date |
| GET | /api/deadline/due-soon?days=N | Documents due within N days (default: 3) |
| GET | /api/deadline/follow-ups?days=N | Follow-up reminders within N days (default: 7) |

## Files Created

| File | Description |
|------|-------------|
| `src/EcsFileNet.Shared/DTOs/DeadlineAlertDto.cs` | DTOs for deadline alerts and summary |
| `src/EcsFileNet.Server/Services/IDeadlineService.cs` | Server deadline service interface |
| `src/EcsFileNet.Server/Services/DeadlineService.cs` | Server deadline service implementation |
| `src/EcsFileNet.Server/Controllers/DeadlineController.cs` | REST controller for deadline endpoints |
| `src/EcsFileNet.Desktop/Services/IDeadlineService.cs` | Client deadline service interface |
| `src/EcsFileNet.Desktop/Services/ApiDeadlineService.cs` | Client API-based deadline service |
| `src/EcsFileNet.Desktop/Converters/AlertTypeToColorConverter.cs` | Converter for alert type badge colors |

## Files Modified

| File | Changes |
|------|---------|
| `src/EcsFileNet.Desktop/ViewModels/DashboardViewModel.cs` | Added deadline properties, LoadAsync command |
| `src/EcsFileNet.Desktop/Views/DashboardView.axaml` | Redesigned with summary cards and alert list |
| `src/EcsFileNet.Desktop/Views/DashboardView.axaml.cs` | Added OnLoaded to trigger LoadAsync |
| `src/EcsFileNet.Desktop/App.axaml` | Registered AlertTypeToColorConverter |
| `src/EcsFileNet.Desktop/App.axaml.cs` | Registered IDeadlineService/ApiDeadlineService |
| `src/EcsFileNet.Server/Program.cs` | Registered IDeadlineService/DeadlineService |

## Dashboard UI Features

### Summary Cards
- **OVERDUE (Red)**: Count of documents past ExpectedCompletionDate
- **DUE SOON (Orange)**: Count due within 3 days
- **FOLLOW-UP (Blue)**: Count with follow-up within 7 days
- **MY TASKS (Green)**: Count of documents assigned to current user

### Alert List
- Alert type badge with color coding
- Document reference number and workflow stage
- Document subject with character ellipsis
- Assigned user display
- Days overdue/until and deadline date

### Welcome Message
Updates dynamically based on status:
- Warns about overdue documents (priority)
- Notifies about due-soon documents
- Shows assigned document count
- "All caught up" when no alerts

## Decisions Made

1. **Excluded stages**: Completed, Archived, and Rejected documents are excluded from alerts
2. **Alert limits**: Summary returns top 10 overdue, 5 due-soon, and 5 follow-up alerts
3. **Days calculation**: Positive = days past due, Negative = days until due
4. **Singleton services**: Desktop services registered as singletons (share ApiClient)
5. **OnLoaded trigger**: Dashboard loads data when view becomes visible (not on construction)

## Issues Encountered

- None - implementation followed plan specifications

## Phase 9 Complete

All workflow engine components are now implemented:
- 09-01: Workflow entities (WorkflowStage, WorkflowTransition, WorkflowAssignment, WorkflowComment)
- 09-02: Server API (WorkflowService, WorkflowController with all endpoints)
- 09-03: Desktop UI (WorkflowPanel, workflow service, integration)
- 09-04: Deadline tracking (DeadlineService, dashboard with alerts)

Ready for Phase 10 (Scanner Integration).
