---
phase: 06-topics-links
plan: 01
subsystem: api
tags: [topics, auto-creation, tagging, crud]
started: 2026-03-08T13:07:24Z
completed: 2026-03-08T13:18:00Z
---

# Phase 6 Plan 1: Topic Service and Controller Summary

**Implemented TopicService with CRUD, auto-creation from document subject, document tagging, and REST API via TopicsController with 8 endpoints.**

## Performance

- 2 tasks completed, 2 commits
- Build: 0 errors, 0 warnings throughout

## Accomplishments

- Nine service methods on ITopicService/TopicService:
  - `GetByIdAsync` — loads topic with DocumentTags and LinkedTopics
  - `GetListAsync` — paginated list with optional name search, ordered by Name
  - `CreateAsync` — manual creation with case-insensitive uniqueness validation
  - `UpdateAsync` — update name/description with uniqueness check (exclude self)
  - `DeleteAsync` — with guard against deleting topics that have tagged documents
  - `GetOrCreateFromSubjectAsync` — auto-creates topic from document subject (trimmed to 500 chars), reuses existing by name
  - `TagDocumentAsync` — adds DocumentTopicTag (idempotent)
  - `UntagDocumentAsync` — removes DocumentTopicTag
  - `GetDocumentTopicsAsync` — returns all topics for a document
- Auto-topic creation wired into DocumentService.CreateAsync: new documents automatically get a PrimaryTopic from their Subject and a DocumentTopicTag linking them
- TopicService registered in DI (Program.cs)
- Three DTOs: TopicDto (with FromEntity mapper), CreateTopicRequest, UpdateTopicRequest (with Required/MaxLength validation)
- TopicsController with 8 REST endpoints:
  - `GET /api/topics` — paginated list with search
  - `GET /api/topics/{id}` — single topic
  - `POST /api/topics` — create (Admin only), 409 on duplicate
  - `PUT /api/topics/{id}` — update (Admin only), 409 on duplicate
  - `DELETE /api/topics/{id}` — delete (Admin only), 409 if has documents
  - `GET /api/topics/{id}/documents` — paginated documents in topic
  - `POST /api/documents/{documentId}/topics/{topicId}` — tag document
  - `DELETE /api/documents/{documentId}/topics/{topicId}` — untag document

## Files Created/Modified

| File | Description |
|------|-------------|
| `src/EcsFileNet.Shared/Models/Topic.cs` | Added CreatedBy property |
| `src/EcsFileNet.Server/Services/ITopicService.cs` | New — service interface with 9 methods |
| `src/EcsFileNet.Server/Services/TopicService.cs` | New — service implementation |
| `src/EcsFileNet.Server/Services/DocumentService.cs` | Wired auto-topic creation in CreateAsync |
| `src/EcsFileNet.Server/Program.cs` | Registered ITopicService in DI |
| `src/EcsFileNet.Shared/DTOs/TopicDto.cs` | New — topic response DTO |
| `src/EcsFileNet.Shared/DTOs/CreateTopicRequest.cs` | New — create request DTO |
| `src/EcsFileNet.Shared/DTOs/UpdateTopicRequest.cs` | New — update request DTO |
| `src/EcsFileNet.Server/Controllers/TopicsController.cs` | New — REST controller with 8 endpoints |

## Decisions Made

- Topic.Id uses `int` (matching existing model) rather than `Guid` as mentioned in plan context — the actual model was already defined with `int Id`
- Added `CreatedBy` property to Topic model since it was referenced in the plan but missing from the existing model
- Used `ToLower()` for case-insensitive name comparison (SQLite-compatible)

## Issues Encountered

None

## Next Step

Ready for 06-02-PLAN.md (Topic Links / Document References)
