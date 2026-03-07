using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for document CRUD operations and barcode image generation.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly IBarcodeService _barcodeService;
    private readonly IFileStorageService _fileStorageService;

    public DocumentsController(IDocumentService documentService, IBarcodeService barcodeService, IFileStorageService fileStorageService)
    {
        _documentService = documentService;
        _barcodeService = barcodeService;
        _fileStorageService = fileStorageService;
    }

    /// <summary>
    /// Creates a new document with optional file upload.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DocumentDto>> Create(
        [FromForm] CreateDocumentRequest request,
        [FromForm] IFormFile? file)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var document = new Document
        {
            Subject = request.Subject,
            CategoryId = request.CategoryId,
            Direction = request.Direction,
            SenderName = request.SenderName,
            SourceEntityId = request.SourceEntityId,
            Urgency = request.Urgency,
            CustomDays = request.CustomDays,
            Confidentiality = request.Confidentiality,
            PreparedByDepartment = request.PreparedByDepartment,
            RecipientPersonName = request.RecipientPersonName,
            RecipientOrgId = request.RecipientOrgId,
            ResponseToId = request.ResponseToId
        };

        var createdBy = User.Identity?.Name ?? "system";

        Stream? fileStream = null;
        string? fileName = null;

        try
        {
            if (file is { Length: > 0 })
            {
                fileStream = file.OpenReadStream();
                fileName = file.FileName;
            }

            var result = await _documentService.CreateAsync(document, fileStream, fileName, createdBy);
            var dto = DocumentDto.FromEntity(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, dto);
        }
        finally
        {
            if (fileStream != null)
                await fileStream.DisposeAsync();
        }
    }

    /// <summary>
    /// Gets a document by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> GetById(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        return Ok(DocumentDto.FromEntity(document));
    }

    /// <summary>
    /// Gets a paginated list of documents, optionally filtered by direction.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(DocumentListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DocumentListResponse>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DocumentDirection? direction = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _documentService.GetListAsync(page, pageSize, direction);

        var response = new DocumentListResponse
        {
            Items = items.Select(DocumentDto.FromEntity).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets a document by its barcode string.
    /// </summary>
    [HttpGet("barcode/{barcode}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> GetByBarcode(string barcode)
    {
        var document = await _documentService.GetByBarcodeAsync(barcode);
        if (document == null)
            return NotFound();

        return Ok(DocumentDto.FromEntity(document));
    }

    /// <summary>
    /// Gets a document by its reference number.
    /// </summary>
    [HttpGet("ref/{refNumber}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> GetByReferenceNumber(string refNumber)
    {
        var document = await _documentService.GetByReferenceNumberAsync(refNumber);
        if (document == null)
            return NotFound();

        return Ok(DocumentDto.FromEntity(document));
    }

    /// <summary>
    /// Gets the barcode image (PNG) for a document.
    /// </summary>
    [HttpGet("{id:guid}/barcode-image")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBarcodeImage(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        var imageBytes = _barcodeService.GenerateBarcode(document.Barcode);
        return File(imageBytes, "image/png", $"{document.Barcode}.png");
    }

    /// <summary>
    /// Streams a document file for inline viewing or download.
    /// </summary>
    [HttpGet("{id:guid}/file")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFile(Guid id, [FromQuery] int? version = null, [FromQuery] bool download = false)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null || !document.Versions.Any())
            return NotFound();

        var docVersion = version.HasValue
            ? document.Versions.FirstOrDefault(v => v.VersionNumber == version.Value)
            : document.Versions.OrderByDescending(v => v.VersionNumber).First();

        if (docVersion == null)
            return NotFound();

        try
        {
            var stream = await _fileStorageService.GetFileAsync(docVersion.FilePath);

            if (download)
                return File(stream, docVersion.ContentType, docVersion.FileName);

            return File(stream, docVersion.ContentType);
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Deletes a document (Admin only).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _documentService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

/// <summary>
/// Response DTO for paginated document list.
/// </summary>
public class DocumentListResponse
{
    public List<DocumentDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
