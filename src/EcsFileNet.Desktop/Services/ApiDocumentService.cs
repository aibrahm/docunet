using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using SharedCreateDocumentRequest = EcsFileNet.Shared.DTOs.CreateDocumentRequest;
using SharedUpdateDocumentRequest = EcsFileNet.Shared.DTOs.UpdateDocumentRequest;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Document service implementation that calls the server API.
/// Provides all document CRUD operations through HTTP.
/// </summary>
public class ApiDocumentService : IDocumentService
{
    private readonly ApiClient _apiClient;

    public ApiDocumentService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> GetAllAsync()
    {
        var dtos = await _apiClient.GetAsync<List<DocumentDto>>("api/documents");
        return dtos?.Select(MapToDocument).ToList() ?? new List<Document>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> SearchAsync(string? query, int? categoryId, DocumentStatus? status)
    {
        var queryString = BuildQueryString(
            ("query", query),
            ("categoryId", categoryId?.ToString()),
            ("status", status?.ToString()));

        var result = await _apiClient.GetAsync<SearchResponse>($"api/search{queryString}");
        return result?.Documents.Select(MapToDocument).ToList() ?? new List<Document>();
    }

    /// <inheritdoc />
    public async Task<Document?> GetByIdAsync(Guid id)
    {
        try
        {
            var dto = await _apiClient.GetAsync<DocumentDto>($"api/documents/{id}");
            return dto != null ? MapToDocument(dto) : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Document>> GetByParentIdAsync(Guid parentId)
    {
        var dtos = await _apiClient.GetAsync<List<DocumentDto>>($"api/documents/{parentId}/children");
        return dtos?.Select(MapToDocument).ToList() ?? new List<Document>();
    }

    /// <inheritdoc />
    public async Task<Document> CreateAsync(CreateDocumentRequest request)
    {
        // Map local DTO to shared DTO
        var apiRequest = new SharedCreateDocumentRequest
        {
            Subject = request.Subject,
            CategoryId = request.CategoryId,
            Sender = request.Sender,
            ReceivedDate = request.ReceivedDate,
            IsOutgoing = request.IsOutgoing,
            ParentDocumentId = request.ParentDocumentId,
            // Extended metadata (Phase 8)
            DocumentType = request.DocumentType,
            SubType = request.SubType,
            SourceEntityId = request.SourceEntityId,
            Urgency = request.Urgency,
            Confidentiality = request.Confidentiality,
            ResponsiblePersonName = request.ResponsiblePersonName,
            ResponsiblePersonPhone = request.ResponsiblePersonPhone,
            ResponsiblePersonEmail = request.ResponsiblePersonEmail,
            RegistrationDate = request.RegistrationDate,
            ExpectedCompletionDate = request.ExpectedCompletionDate,
            FollowUpDate = request.FollowUpDate,
            Notes = request.Notes,
            EnableOcr = request.EnableOcr,
            OcrRegions = request.OcrRegions
        };

        var dto = await _apiClient.PostAsync<DocumentDto>("api/documents", apiRequest);
        var document = MapToDocument(dto!);

        // If initial file content was provided, upload it as version 1
        if (request.InitialFileContent != null && request.InitialFileName != null)
        {
            await AddVersionAsync(document.Id, request.InitialFileContent, request.InitialFileName);
        }

        return document;
    }

    /// <inheritdoc />
    public async Task<Document> UpdateAsync(Guid id, UpdateDocumentRequest request)
    {
        // Map local DTO to shared DTO
        var apiRequest = new SharedUpdateDocumentRequest
        {
            Subject = request.Subject,
            Sender = request.Sender,
            CategoryId = request.CategoryId,
            Status = request.Status
        };

        var dto = await _apiClient.PutAsync<DocumentDto>($"api/documents/{id}", apiRequest);
        return MapToDocument(dto!);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id)
    {
        await _apiClient.DeleteAsync($"api/documents/{id}");
    }

    /// <inheritdoc />
    public async Task<DocumentVersion> AddVersionAsync(Guid documentId, Stream content, string originalFileName)
    {
        var dto = await _apiClient.PostFileAsync<DocumentVersionDto>(
            $"api/documents/{documentId}/versions",
            content,
            originalFileName);
        return MapToDocumentVersion(dto!);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentVersion>> GetVersionsAsync(Guid documentId)
    {
        var dtos = await _apiClient.GetAsync<List<DocumentVersionDto>>($"api/documents/{documentId}/versions");
        return dtos?.Select(MapToDocumentVersion).ToList() ?? new List<DocumentVersion>();
    }

    /// <inheritdoc />
    public async Task<Attachment> AddAttachmentAsync(Guid documentId, Stream content, string originalFileName, string? description)
    {
        var dto = await _apiClient.PostFileAsync<AttachmentDto>(
            $"api/documents/{documentId}/attachments",
            content,
            originalFileName,
            "description",
            description);
        return MapToAttachment(dto!);
    }

    /// <inheritdoc />
    public async Task DeleteAttachmentAsync(Guid attachmentId)
    {
        await _apiClient.DeleteAsync($"api/documents/attachments/{attachmentId}");
    }

    /// <inheritdoc />
    public async Task<string> GenerateReferenceNumberAsync(bool isOutgoing)
    {
        var result = await _apiClient.GetAsync<string>($"api/documents/reference-number?isOutgoing={isOutgoing}");
        return result ?? string.Empty;
    }

    // Helper methods

    private static string BuildQueryString(params (string key, string? value)[] parameters)
    {
        var nonEmpty = parameters.Where(p => !string.IsNullOrEmpty(p.value));
        if (!nonEmpty.Any()) return string.Empty;
        return "?" + string.Join("&", nonEmpty.Select(p => $"{p.key}={Uri.EscapeDataString(p.value!)}"));
    }

    private static Document MapToDocument(DocumentDto dto)
    {
        return new Document
    {
        Id = dto.Id,
        ReferenceNumber = dto.ReferenceNumber,
        Barcode = dto.Barcode,
        Subject = dto.Subject,
        Content = dto.Content,
        CategoryId = dto.CategoryId,
        Sender = dto.Sender,
        ReceivedDate = dto.ReceivedDate,
        Status = dto.Status,
        OcrStatus = dto.OcrStatus,
        ParentDocumentId = dto.ParentDocumentId,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt,
        CreatedBy = dto.CreatedBy,
        UpdatedBy = dto.UpdatedBy,
        Category = dto.CategoryName != null ? new Category { Id = dto.CategoryId, Name = dto.CategoryName } : null!,
        // Extended metadata (Phase 8)
        DocumentType = dto.DocumentType,
        SubType = dto.SubType,
        SourceEntityId = dto.SourceEntityId,
        Urgency = dto.Urgency,
        Confidentiality = dto.Confidentiality,
        ResponsiblePersonName = dto.ResponsiblePersonName,
        ResponsiblePersonPhone = dto.ResponsiblePersonPhone,
        ResponsiblePersonEmail = dto.ResponsiblePersonEmail,
        RegistrationDate = dto.RegistrationDate,
        ExpectedCompletionDate = dto.ExpectedCompletionDate,
        ActualCompletionDate = dto.ActualCompletionDate,
        FollowUpDate = dto.FollowUpDate,
        Notes = dto.Notes,
        // Populate SourceEntity if name is provided
        SourceEntity = dto.SourceEntityId.HasValue && dto.SourceEntityName != null
            ? new SourceEntity { Id = dto.SourceEntityId.Value, Name = dto.SourceEntityName }
            : null,
        Versions = dto.Versions?.Select(MapToDocumentVersion).ToList() ?? new(),
        Attachments = dto.Attachments?.Select(MapToAttachment).ToList() ?? new()
    };
    }

    private static DocumentVersion MapToDocumentVersion(DocumentVersionDto dto) => new()
    {
        Id = dto.Id,
        DocumentId = dto.DocumentId,
        VersionNumber = dto.VersionNumber,
        OriginalFileName = dto.OriginalFileName,
        MimeType = dto.MimeType,
        FileSize = dto.FileSize,
        CreatedAt = dto.CreatedAt,
        CreatedBy = dto.CreatedBy
    };

    private static Attachment MapToAttachment(AttachmentDto dto) => new()
    {
        Id = dto.Id,
        DocumentId = dto.DocumentId,
        OriginalFileName = dto.OriginalFileName,
        MimeType = dto.MimeType,
        FileSize = dto.FileSize,
        Description = dto.Description,
        CreatedAt = dto.CreatedAt,
        CreatedBy = dto.CreatedBy
    };
}
