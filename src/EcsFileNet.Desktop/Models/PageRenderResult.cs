namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Represents the result of rendering a single document page.
/// </summary>
public class PageRenderResult
{
    /// <summary>
    /// Gets the 1-based page number.
    /// </summary>
    public int PageNumber { get; init; }

    /// <summary>
    /// Gets the rendered bitmap for display.
    /// </summary>
    public Avalonia.Media.Imaging.Bitmap Bitmap { get; init; } = null!;

    /// <summary>
    /// Gets the page width at 72 DPI (PDF units).
    /// </summary>
    public int OriginalWidth { get; init; }

    /// <summary>
    /// Gets the page height at 72 DPI (PDF units).
    /// </summary>
    public int OriginalHeight { get; init; }

    /// <summary>
    /// Gets the actual rendered bitmap width in pixels.
    /// </summary>
    public int RenderedWidth { get; init; }

    /// <summary>
    /// Gets the actual rendered bitmap height in pixels.
    /// </summary>
    public int RenderedHeight { get; init; }
}
