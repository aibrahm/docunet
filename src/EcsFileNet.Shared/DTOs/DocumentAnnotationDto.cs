using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// DTO for document annotation data.
/// </summary>
public record DocumentAnnotationDto
{
    public Guid Id { get; init; }
    public Guid DocumentId { get; init; }
    public int PageNumber { get; init; }
    public AnnotationType Type { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
    public double Width { get; init; }
    public double Height { get; init; }
    public string? Text { get; init; }
    public string Color { get; init; } = "#FFFF00";
    public double Opacity { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public string CreatedByDisplayName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// Creates a DTO from an entity.
    /// </summary>
    public static DocumentAnnotationDto FromEntity(DocumentAnnotation annotation) => new()
    {
        Id = annotation.Id,
        DocumentId = annotation.DocumentId,
        PageNumber = annotation.PageNumber,
        Type = annotation.Type,
        X = annotation.X,
        Y = annotation.Y,
        Width = annotation.Width,
        Height = annotation.Height,
        Text = annotation.Text,
        Color = annotation.Color,
        Opacity = annotation.Opacity,
        CreatedBy = annotation.CreatedBy,
        CreatedByDisplayName = annotation.CreatedByDisplayName,
        CreatedAt = annotation.CreatedAt,
        UpdatedAt = annotation.UpdatedAt,
        UpdatedBy = annotation.UpdatedBy
    };
}
