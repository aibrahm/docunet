using EcsFileNet.Server.Data;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service implementation for document annotation operations.
/// </summary>
public class AnnotationService : IAnnotationService
{
    private readonly EcsFileNetDbContext _context;

    public AnnotationService(EcsFileNetDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsAsync(Guid documentId)
    {
        var annotations = await _context.DocumentAnnotations
            .Where(a => a.DocumentId == documentId)
            .OrderBy(a => a.PageNumber)
            .ThenBy(a => a.CreatedAt)
            .ToListAsync();

        return annotations.Select(DocumentAnnotationDto.FromEntity).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DocumentAnnotationDto>> GetAnnotationsForPageAsync(Guid documentId, int pageNumber)
    {
        var annotations = await _context.DocumentAnnotations
            .Where(a => a.DocumentId == documentId && a.PageNumber == pageNumber)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();

        return annotations.Select(DocumentAnnotationDto.FromEntity).ToList();
    }

    /// <inheritdoc />
    public async Task<DocumentAnnotationDto?> GetAnnotationAsync(Guid annotationId)
    {
        var annotation = await _context.DocumentAnnotations
            .FirstOrDefaultAsync(a => a.Id == annotationId);

        return annotation != null ? DocumentAnnotationDto.FromEntity(annotation) : null;
    }

    /// <inheritdoc />
    public async Task<DocumentAnnotationDto> CreateAnnotationAsync(
        Guid documentId,
        CreateAnnotationRequest request,
        string username,
        string displayName)
    {
        // Verify document exists
        var documentExists = await _context.Documents.AnyAsync(d => d.Id == documentId);
        if (!documentExists)
        {
            throw new KeyNotFoundException($"Document with ID {documentId} not found");
        }

        var annotation = new DocumentAnnotation
        {
            Id = Guid.NewGuid(),
            DocumentId = documentId,
            PageNumber = request.PageNumber,
            Type = request.Type,
            X = request.X,
            Y = request.Y,
            Width = request.Width,
            Height = request.Height,
            Text = request.Text,
            Color = request.Color,
            Opacity = request.Opacity,
            CreatedBy = username,
            CreatedByDisplayName = displayName,
            CreatedAt = DateTime.UtcNow
        };

        _context.DocumentAnnotations.Add(annotation);
        await _context.SaveChangesAsync();

        return DocumentAnnotationDto.FromEntity(annotation);
    }

    /// <inheritdoc />
    public async Task<DocumentAnnotationDto> UpdateAnnotationAsync(
        Guid annotationId,
        UpdateAnnotationRequest request,
        string username)
    {
        var annotation = await _context.DocumentAnnotations
            .FirstOrDefaultAsync(a => a.Id == annotationId);

        if (annotation == null)
        {
            throw new KeyNotFoundException($"Annotation with ID {annotationId} not found");
        }

        // Update only provided fields
        if (request.X.HasValue)
            annotation.X = request.X.Value;
        if (request.Y.HasValue)
            annotation.Y = request.Y.Value;
        if (request.Width.HasValue)
            annotation.Width = request.Width.Value;
        if (request.Height.HasValue)
            annotation.Height = request.Height.Value;
        if (request.Text != null)
            annotation.Text = request.Text;
        if (request.Color != null)
            annotation.Color = request.Color;
        if (request.Opacity.HasValue)
            annotation.Opacity = request.Opacity.Value;

        annotation.UpdatedAt = DateTime.UtcNow;
        annotation.UpdatedBy = username;

        await _context.SaveChangesAsync();

        return DocumentAnnotationDto.FromEntity(annotation);
    }

    /// <inheritdoc />
    public async Task DeleteAnnotationAsync(Guid annotationId)
    {
        var annotation = await _context.DocumentAnnotations
            .FirstOrDefaultAsync(a => a.Id == annotationId);

        if (annotation == null)
        {
            throw new KeyNotFoundException($"Annotation with ID {annotationId} not found");
        }

        _context.DocumentAnnotations.Remove(annotation);
        await _context.SaveChangesAsync();
    }
}
