using EcsFileNet.Shared.Models;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for creating a new annotation.
/// </summary>
public record CreateAnnotationRequest
{
    /// <summary>
    /// 1-based page number where the annotation is located.
    /// </summary>
    public required int PageNumber { get; init; }

    /// <summary>
    /// Type of annotation.
    /// </summary>
    public required AnnotationType Type { get; init; }

    /// <summary>
    /// X coordinate in page units (72 DPI).
    /// </summary>
    public required double X { get; init; }

    /// <summary>
    /// Y coordinate in page units (72 DPI).
    /// </summary>
    public required double Y { get; init; }

    /// <summary>
    /// Width in page units (72 DPI).
    /// </summary>
    public required double Width { get; init; }

    /// <summary>
    /// Height in page units (72 DPI).
    /// </summary>
    public required double Height { get; init; }

    /// <summary>
    /// Text content (for notes/comments).
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// Color in hex format. Default is yellow (#FFFF00).
    /// </summary>
    public string Color { get; init; } = "#FFFF00";

    /// <summary>
    /// Opacity level (0.0 to 1.0). Default 40%.
    /// </summary>
    public double Opacity { get; init; } = 0.4;
}
