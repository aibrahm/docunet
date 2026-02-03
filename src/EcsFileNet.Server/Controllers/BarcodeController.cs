using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// API endpoints for barcode image generation.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BarcodeController : ControllerBase
{
    private readonly IBarcodeService _barcodeService;
    private readonly IDocumentService _documentService;

    public BarcodeController(IBarcodeService barcodeService, IDocumentService documentService)
    {
        _barcodeService = barcodeService;
        _documentService = documentService;
    }

    /// <summary>
    /// Generate barcode image for arbitrary content.
    /// </summary>
    /// <param name="content">Barcode content to encode.</param>
    /// <param name="width">Image width (default 300).</param>
    /// <param name="height">Image height (default 100).</param>
    [HttpGet("generate")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "image/png")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GenerateBarcode(
        [FromQuery] string content,
        [FromQuery] int width = 300,
        [FromQuery] int height = 100)
    {
        if (string.IsNullOrWhiteSpace(content))
            return BadRequest(new { message = "Content is required" });

        var imageBytes = _barcodeService.GenerateBarcode(content, width, height);
        return File(imageBytes, "image/png", $"barcode-{content}.png");
    }

    /// <summary>
    /// Generate barcode image for a specific document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    [HttpGet("document/{documentId:guid}")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "image/png")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentBarcode(Guid documentId)
    {
        var document = await _documentService.GetByIdAsync(documentId);

        if (document == null)
            return NotFound(new { message = "Document not found" });

        if (string.IsNullOrEmpty(document.Barcode))
            return NotFound(new { message = "Document does not have a barcode" });

        var imageBytes = _barcodeService.GenerateBarcode(document.Barcode);
        return File(imageBytes, "image/png", $"barcode-{document.Barcode}.png");
    }

    /// <summary>
    /// Generate printable barcode label for a document.
    /// </summary>
    /// <param name="documentId">The document ID.</param>
    [HttpGet("document/{documentId:guid}/label")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "image/png")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentBarcodeLabel(Guid documentId)
    {
        var document = await _documentService.GetByIdAsync(documentId);

        if (document == null)
            return NotFound(new { message = "Document not found" });

        if (string.IsNullOrEmpty(document.Barcode))
            return NotFound(new { message = "Document does not have a barcode" });

        var imageBytes = _barcodeService.GenerateBarcodeLabel(document.Barcode, document.Subject);
        return File(imageBytes, "image/png", $"label-{document.Barcode}.png");
    }
}
