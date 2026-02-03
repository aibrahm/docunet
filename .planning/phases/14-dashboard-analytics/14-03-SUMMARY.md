# Phase 14-03: Client Analytics Service - Summary

## Overview
Created the Desktop client analytics service that consumes the server API. This provides analytics data access for the dashboard ViewModel via HTTP API calls.

## Completed Tasks

### Task 1: Create IAnalyticsService interface for Desktop
**Files:** `src/EcsFileNet.Desktop/Services/IAnalyticsService.cs`

Created interface with 5 methods matching server API endpoints:
- `GetOverviewAsync()` - Complete dashboard analytics (nullable for error handling)
- `GetByStageAsync()` - Document counts by workflow stage
- `GetByTypeAsync()` - Document counts by type (Incoming/Outgoing/Internal)
- `GetBySourceAsync(top)` - Document counts by source entity
- `GetProcessingTimesAsync()` - Average processing times per workflow stage

### Task 2: Create ApiAnalyticsService implementation
**Files:** `src/EcsFileNet.Desktop/Services/ApiAnalyticsService.cs`

Implemented API client following established `ApiDeadlineService` pattern:
- Uses `ApiClient` for HTTP GET requests with JSON deserialization
- Implements all 5 `IAnalyticsService` methods
- Returns null/empty collections on errors for graceful degradation
- Dashboard degrades gracefully if analytics API unavailable

### Task 3: Register analytics service in DI
**Files:** `src/EcsFileNet.Desktop/App.axaml.cs`

Added singleton registration in `ConfigureApiModeServices`:
```csharp
services.AddSingleton<ApiAnalyticsService>();
services.AddSingleton<IAnalyticsService>(sp => sp.GetRequiredService<ApiAnalyticsService>());
```

Singleton is appropriate because `ApiAnalyticsService` is stateless and shares the `ApiClient`.

## Verification
- [x] `dotnet build src/EcsFileNet.Desktop` succeeds
- [x] `IAnalyticsService.cs` has 5 methods
- [x] `ApiAnalyticsService.cs` implements all 5 methods
- [x] Service registered in `App.axaml.cs`

## Commits
1. `feat(14-03): create desktop IAnalyticsService interface` - aeb1487
2. `feat(14-03): create ApiAnalyticsService implementation` - 71fd07e
3. `feat(14-03): register analytics service in DI` - 9bc6156

## Notes
- API endpoints match those created in Plan 14-01 on the server side
- Error handling follows the pattern of returning null for overview and empty collections for list methods
- Service is now available via DI for use in dashboard ViewModels (Plan 14-04 and 14-05)
