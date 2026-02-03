namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request DTO for updating an existing annotation.
/// All fields are optional; only provided fields will be updated.
/// </summary>
public record UpdateAnnotationRequest
{
    /// <summary>
    /// New X coordinate in page units (72 DPI).
    /// </summary>
    public double? X { get; init; }

    /// <summary>
    /// New Y coordinate in page units (72 DPI).
    /// </summary>
    public double? Y { get; init; }

    /// <summary>
    /// New width in page units (72 DPI).
    /// </summary>
    public double? Width { get; init; }

    /// <summary>
    /// New height in page units (72 DPI).
    /// </summary>
    public double? Height { get; init; }

    /// <summary>
    /// New text content (for notes/comments).
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// New color in hex format.
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    /// New opacity level (0.0 to 1.0).
    /// </summary>
    public double? Opacity { get; init; }
}
