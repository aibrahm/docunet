# Plan 01-02 Summary: Rewrite Domain Models

**Status:** Complete
**Duration:** ~15 minutes

## Tasks Completed

1. **Create new enums and simple entities** — Created/rewrote 6 enums and 6 new entity classes; deleted 19 obsolete model files
   - Commit: d9f27c8
   - Files created: DocumentDirection.cs, TimelineEntryType.cs, NotificationType.cs, Topic.cs, DocumentTopicTag.cs, TopicLink.cs, DocumentReference.cs, TimelineEntry.cs, Notification.cs
   - Files rewritten: DocumentStatus.cs, UrgencyLevel.cs, ConfidentialityLevel.cs
   - Files deleted: DocumentKeyword.cs, DocumentAnnotation.cs, DocumentSignature.cs, SignatureStatus.cs, SignatureRole.cs, WorkflowStage.cs, WorkflowTransition.cs, WorkflowAssignment.cs, WorkflowComment.cs, AuditLog.cs, AuditAction.cs, OcrStatus.cs, AnnotationType.cs, DocumentSubType.cs, LinkType.cs, SearchResult.cs, Attachment.cs, DocumentLink.cs, DocumentType.cs, OcrRegion.cs (untracked)

2. **Rewrite Document, Category, SourceEntity, and DocumentVersion models** — Complete rewrite of all core entities to match REQUIREMENTS.md Section 2.1; also deleted 19 obsolete DTOs and rewrote remaining DTOs to match new models
   - Commit: 27b9cf4
   - Files rewritten: Document.cs, Category.cs, SourceEntity.cs, DocumentVersion.cs
   - DTOs rewritten: DocumentDto.cs, CreateDocumentRequest.cs, UpdateDocumentRequest.cs, DocumentVersionDto.cs, AnalyticsDtos.cs, CategoryDto.cs, CreateCategoryRequest.cs, UpdateCategoryRequest.cs, SourceEntityDto.cs, CreateSourceEntityRequest.cs, UpdateSourceEntityRequest.cs
   - DTOs deleted: AttachmentDto.cs, DocumentAnnotationDto.cs, DocumentLinkDto.cs, DocumentSignatureDto.cs, SearchResultDto.cs, AuditLogDto.cs, CreateAnnotationRequest.cs, UpdateAnnotationRequest.cs, CreateLinkRequest.cs, WorkflowTransitionDto.cs, WorkflowAssignmentDto.cs, WorkflowCommentDto.cs, TransitionDocumentRequest.cs, AssignDocumentRequest.cs, AddWorkflowCommentRequest.cs, ArchivedDocumentDto.cs, ArchiveStatisticsDto.cs, ArchiveDocumentRequest.cs, DeadlineAlertDto.cs

## Verification

- [x] All enums match REQUIREMENTS.md Section 2.5 exactly (DocumentDirection, DocumentStatus, UrgencyLevel, ConfidentialityLevel, TimelineEntryType, NotificationType)
- [x] Document entity matches REQUIREMENTS.md Section 2.1 ER diagram (all properties, navigation properties, and FKs)
- [x] All obsolete model files deleted (19 tracked + 1 untracked)
- [x] New entities created: Topic, DocumentTopicTag, TopicLink, DocumentReference, TimelineEntry, Notification
- [x] `dotnet build src/EcsFileNet.Shared/EcsFileNet.Shared.csproj` succeeds with 0 errors, 0 warnings

## Notes

- DTOs in the Shared project also had to be cleaned up because they referenced deleted model types (Attachment, DocumentLink, AuditLog, etc.). 19 obsolete DTOs were deleted and 11 remaining DTOs were rewritten to match the new domain model. This was not explicitly in the plan but was necessary for the Shared project to build.
- OcrRegion.cs was untracked (not in git) so it was deleted with `rm` rather than `git rm`.
- Category was simplified: removed NameEn, CreatedAt, UpdatedAt (spec only shows Id, Name, IsActive).
- SourceEntity was simplified: removed Code, NameEn, DisplayOrder, CreatedAt, UpdatedAt (spec only shows Id, Name, IsActive).
- DocumentVersion Id changed from Guid to int, field names aligned (FileName, ContentType instead of OriginalFileName, MimeType).
