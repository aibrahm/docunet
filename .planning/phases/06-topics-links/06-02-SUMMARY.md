---
phase: 06-topics-links
plan: 02
subsystem: api, ui
tags: [document-linking, response-to, references, topics, auto-threading]
started: 2026-03-08T13:11:00Z
completed: 2026-03-08T13:32:00Z
---

# Phase 6 Plan 2: Document Linking and UI Summary

**Implemented DocumentLinkService with Response To, References, and search. Added Links & References and Topics UI sections to document detail page.**

## Performance

- 2 tasks completed, 2 commits
- Build: 0 errors, 0 warnings throughout

## Accomplishments

- DocumentLinkService with 7 methods:
  - `SetResponseToAsync` — sets reply-to link with auto-topic-threading (inherits target's PrimaryTopic)
  - `ClearResponseToAsync` — removes reply-to link, preserves topic association
  - `AddReferenceAsync` — creates DocumentReference with timeline entry, validates no self-reference/duplicates
  - `RemoveReferenceAsync` — removes DocumentReference with timeline entry
  - `GetReferencesAsync` — returns outgoing references as DocumentReferenceDto list
  - `GetReferencedByAsync` — returns incoming references as DocumentReferenceDto list
  - `SearchDocumentsForLinkingAsync` — searches by ReferenceNumber, Barcode, or Subject (case-insensitive), excludes current doc
- 6 API endpoints on DocumentsController:
  - `POST /api/documents/{id}/response-to` — set response-to link
  - `DELETE /api/documents/{id}/response-to` — clear response-to link
  - `POST /api/documents/{id}/references` — add reference
  - `DELETE /api/documents/{id}/references/{targetId}` — remove reference
  - `GET /api/documents/{id}/references` — get outgoing + incoming references
  - `GET /api/documents/search-for-linking?query=xxx&excludeId=yyy` — search for linkable documents
- Document detail page UI additions:
  - **Topics card**: primary topic badge, additional topic tags with remove buttons, topic search to add tags
  - **Links & References card**: Response To view/set/change/remove with search, Responses (inverse, read-only), outgoing References with add/remove, incoming Referenced By (read-only)
  - All actions show inline success/error feedback
  - Search UI with Enter key support for all search inputs
- DocumentService.GetByIdAsync now includes PrimaryTopic, ResponseTo, and Responses navigation properties

## Files Created/Modified

| File | Description |
|------|-------------|
| `src/EcsFileNet.Shared/DTOs/LinkDocumentRequest.cs` | New — request DTO for linking |
| `src/EcsFileNet.Shared/DTOs/DocumentReferenceDto.cs` | New — response DTO for references/search results |
| `src/EcsFileNet.Server/Services/IDocumentLinkService.cs` | New — service interface with 7 methods |
| `src/EcsFileNet.Server/Services/DocumentLinkService.cs` | New — service implementation with auto-threading |
| `src/EcsFileNet.Server/Controllers/DocumentsController.cs` | Added 6 linking endpoints, injected IDocumentLinkService |
| `src/EcsFileNet.Server/Program.cs` | Registered IDocumentLinkService in DI |
| `src/EcsFileNet.Server/Components/Pages/DocumentDetail.razor` | Added Topics, Links & References cards with full CRUD UI |
| `src/EcsFileNet.Server/Services/DocumentService.cs` | Added PrimaryTopic, ResponseTo, Responses includes to GetByIdAsync |

## Decisions Made

- Reused `_linkMessage`/`_linkSuccess` pattern for inline feedback (consistent with existing `_workflowMessage` pattern)
- Topics card placed above Links card in right column for visual hierarchy
- Primary topic tag is protected — cannot be removed via UI (per plan spec)
- Used separate search queries for Response To, References, and Topics to allow independent searches

## Issues Encountered

- Task 1 files (DTOs, service, endpoints, DI) were already committed in a prior session's commit (bbf2f59). Task 1 was effectively already complete; Task 2 was the new work.

## Next Step

Ready for 06-03-PLAN.md (Topic List Page / Topic Links)
