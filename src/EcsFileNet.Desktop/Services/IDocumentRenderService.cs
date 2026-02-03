using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for rendering document pages to bitmaps.
/// Supports PDF, TIFF, and common image formats.
/// </summary>
public interface IDocumentRenderService
{
    /// <summary>
    /// Gets the number of pages in a document file.
    /// </summary>
    /// <param name="filePath">Path to the document file.</param>
    /// <returns>The number of pages in the document.</returns>
    Task<int> GetPageCountAsync(string filePath);

    /// <summary>
    /// Gets the number of pages from a stream (for API-fetched content).
    /// </summary>
    /// <param name="stream">The document stream.</param>
    /// <param name="mimeType">The MIME type of the document.</param>
    /// <returns>The number of pages in the document.</returns>
    Task<int> GetPageCountAsync(Stream stream, string mimeType);

    /// <summary>
    /// Renders a specific page from a document file.
    /// </summary>
    /// <param name="filePath">Path to the document file.</param>
    /// <param name="pageNumber">1-based page number.</param>
    /// <param name="dpi">Resolution for rendering (default 150 for screen viewing).</param>
    /// <returns>The rendered page result containing the bitmap and metadata.</returns>
    Task<PageRenderResult> RenderPageAsync(string filePath, int pageNumber, int dpi = 150);

    /// <summary>
    /// Renders a specific page from a stream.
    /// </summary>
    /// <param name="stream">The document stream.</param>
    /// <param name="mimeType">The MIME type of the document.</param>
    /// <param name="pageNumber">1-based page number.</param>
    /// <param name="dpi">Resolution for rendering (default 150 for screen viewing).</param>
    /// <returns>The rendered page result containing the bitmap and metadata.</returns>
    Task<PageRenderResult> RenderPageAsync(Stream stream, string mimeType, int pageNumber, int dpi = 150);

    /// <summary>
    /// Checks if the service can render the given MIME type.
    /// </summary>
    /// <param name="mimeType">The MIME type to check.</param>
    /// <returns>True if the MIME type is supported for rendering.</returns>
    bool CanRender(string mimeType);

    /// <summary>
    /// Gets the list of supported MIME types for rendering.
    /// </summary>
    IReadOnlyList<string> SupportedMimeTypes { get; }
}
