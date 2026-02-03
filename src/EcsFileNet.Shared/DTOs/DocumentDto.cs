using System;
using System.Linq;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Flattened document DTO for API responses.
/// </summary>
public record DocumentDto
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string? Barcode { get; init; }
    public string Subject { get; init; } = string.Empty;
    public string? Content { get; init; }
    public int CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? Sender { get; init; }
    public DateTime ReceivedDate { get; init; }
    public DocumentStatus Status { get; init; }
    public string WorkflowStage { get; init; } = "Draft";
    public OcrStatus OcrStatus { get; init; }
    public DateTime CreatedAt { get; init; }
    public string? CreatedBy { get; init; }
    public DateTime UpdatedAt { get; init; }
    public string? UpdatedBy { get; init; }
    public Guid? ParentDocumentId { get; init; }
    public int VersionCount { get; init; }
    public int AttachmentCount { get; init; }
    public int TransitionCount { get; init; }
    public int CommentCount { get; init; }
    public string? AssignedToUsername { get; init; }
    public string? AssignedToDisplayName { get; init; }

    // Extended metadata fields (Phase 8)
    public DocumentType DocumentType { get; init; }
    public DocumentSubType SubType { get; init; }
    public int? SourceEntityId { get; init; }
    public string? SourceEntityName { get; init; }
    public UrgencyLevel Urgency { get; init; }
    public ConfidentialityLevel Confidentiality { get; init; }
    public string? ResponsiblePersonName { get; init; }
    public string? ResponsiblePersonPhone { get; init; }
    public string? ResponsiblePersonEmail { get; init; }
    public DateTime? RegistrationDate { get; init; }
    public DateTime? ExpectedCompletionDate { get; init; }
    public DateTime? ActualCompletionDate { get; init; }
    public DateTime? FollowUpDate { get; init; }
    public string? Notes { get; init; }

    /// <summary>
    /// Maps a Document entity to a DocumentDto.
    /// </summary>
    public static DocumentDto FromEntity(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            ReferenceNumber = document.ReferenceNumber,
            Barcode = document.Barcode,
            Subject = document.Subject,
            Content = document.Content,
            CategoryId = document.CategoryId,
            CategoryName = document.Category?.Name,
            Sender = document.Sender,
            ReceivedDate = document.ReceivedDate,
            Status = document.Status,
            OcrStatus = document.OcrStatus,
            CreatedAt = document.CreatedAt,
            CreatedBy = document.CreatedBy,
            UpdatedAt = document.UpdatedAt,
            UpdatedBy = document.UpdatedBy,
            ParentDocumentId = document.ParentDocumentId,
            VersionCount = document.Versions?.Count ?? 0,
            AttachmentCount = document.Attachments?.Count ?? 0,
            WorkflowStage = document.WorkflowStage.ToString(),
            TransitionCount = document.WorkflowTransitions?.Count ?? 0,
            CommentCount = document.WorkflowComments?.Count ?? 0,
            AssignedToUsername = document.WorkflowAssignments?.FirstOrDefault(a => a.IsActive)?.AssignedToUsername,
            AssignedToDisplayName = document.WorkflowAssignments?.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName,
            // Extended metadata
            DocumentType = document.DocumentType,
            SubType = document.SubType,
            SourceEntityId = document.SourceEntityId,
            SourceEntityName = document.SourceEntity?.Name,
            Urgency = document.Urgency,
            Confidentiality = document.Confidentiality,
            ResponsiblePersonName = document.ResponsiblePersonName,
            ResponsiblePersonPhone = document.ResponsiblePersonPhone,
            ResponsiblePersonEmail = document.ResponsiblePersonEmail,
            RegistrationDate = document.RegistrationDate,
            ExpectedCompletionDate = document.ExpectedCompletionDate,
            ActualCompletionDate = document.ActualCompletionDate,
            FollowUpDate = document.FollowUpDate,
            Notes = document.Notes
        };
    }
}
