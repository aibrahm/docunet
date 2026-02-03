# Phase 14-01: Analytics API - Summary

## Overview
Created the analytics data model and server API for dashboard charts and statistics. This provides aggregated data for workflow stage distribution, document type counts, source entity statistics, and processing time metrics.

## Completed Tasks

### Task 1: Create analytics DTOs
**Files:** `src/EcsFileNet.Shared/DTOs/AnalyticsDtos.cs`

Created 5 record DTOs for analytics data:
- `WorkflowStageCountDto` - Count of documents by workflow stage
- `DocumentTypeCountDto` - Count of documents by type (Incoming/Outgoing/Internal)
- `SourceEntityCountDto` - Count of documents by source entity
- `ProcessingTimeDto` - Average processing time per stage (in hours)
- `DashboardAnalyticsDto` - Combined overview with totals and all distributions

### Task 2: Create AnalyticsService with aggregation queries
**Files:**
- `src/EcsFileNet.Server/Services/IAnalyticsService.cs`
- `src/EcsFileNet.Server/Services/AnalyticsService.cs`

Implemented service with EF Core aggregation:
- `GetOverviewAsync()` - Combined dashboard analytics (total, this month, this week + all distributions)
- `GetByStageAsync()` - Group by WorkflowStage enum
- `GetByTypeAsync()` - Group by DocumentType enum
- `GetBySourceAsync(top)` - Group by SourceEntityId with name lookup, top N results
- `GetProcessingTimesAsync()` - Calculate average time in each stage from WorkflowTransition history

### Task 3: Create AnalyticsController and register service
**Files:**
- `src/EcsFileNet.Server/Controllers/AnalyticsController.cs`
- `src/EcsFileNet.Server/Program.cs`

Created REST API endpoints:
| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/analytics/overview` | GET | Complete dashboard analytics |
| `/api/analytics/by-stage` | GET | Document counts by workflow stage |
| `/api/analytics/by-type` | GET | Document counts by type |
| `/api/analytics/by-source` | GET | Top sources by document count (query param: `top`) |
| `/api/analytics/processing-times` | GET | Average processing times per stage |

All endpoints require authorization.

## Verification
- [x] `dotnet build src/EcsFileNet.Shared` succeeds
- [x] `dotnet build src/EcsFileNet.Server` succeeds
- [x] AnalyticsDtos.cs has 5 record types
- [x] AnalyticsService implements all 5 methods
- [x] AnalyticsController has 5 endpoints
- [x] Service registered in Program.cs

## Commits
1. `feat(14-01): create analytics DTOs` - 3eec8e1
2. `feat(14-01): create analytics service with aggregation queries` - 11f082b
3. `feat(14-01): create analytics controller and register service` - 7e2e3a0

## Notes
- Processing time calculation uses WorkflowTransition history to compute average duration between stage transitions
- Source entity counts include "Unspecified" for documents without a source entity
- Dashboard overview calculates "this month" from first of current month and "this week" from Monday of current week (UTC)
