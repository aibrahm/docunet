using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for document annotation operations.
/// </summary>
public interface IAnnotationService
{
    /// <summary>
    /// Gets all annotations for a document.
    /// </summary>
    Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsAsync(Guid documentId);

    /// <summary>
    /// Gets annotations for a specific page of a document.
    /// </summary>
    Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsForPageAsync(Guid documentId, int pageNumber);

    /// <summary>
    /// Gets a single annotation by ID.
    /// </summary>
    Task<DocumentAnnotationDto?> GetAnnotationAsync(Guid annotationId);

    /// <summary>
    /// Creates a new annotation on a document.
    /// </summary>
    Task<DocumentAnnotationDto> CreateAnnotationAsync(
        Guid documentId,
        CreateAnnotationRequest request,
        string username,
        string displayName);

    /// <summary>
    /// Updates an existing annotation.
    /// </summary>
    Task<DocumentAnnotationDto> UpdateAnnotationAsync(
        Guid annotationId,
        UpdateAnnotationRequest request,
        string username);

    /// <summary>
    /// Deletes an annotation.
    /// </summary>
    Task DeleteAnnotationAsync(Guid annotationId);
}
