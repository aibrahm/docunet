using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for document CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPdfService _pdfService;
    private readonly IDocumentLinkService _documentLinkService;
    private readonly IBarcodeService _barcodeService;

    public DocumentsController(IDocumentService documentService, IFileStorageService fileStorageService, IPdfService pdfService, IDocumentLinkService documentLinkService, IBarcodeService barcodeService)
    {
        _documentService = documentService;
        _fileStorageService = fileStorageService;
        _pdfService = pdfService;
        _documentLinkService = documentLinkService;
        _barcodeService = barcodeService;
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

        // File upload validation
        if (file is { Length: > 0 })
        {
            const long maxFileSize = 50 * 1024 * 1024; // 50 MB
            if (file.Length > maxFileSize)
                return BadRequest(new { error = $"File size ({file.Length / (1024.0 * 1024.0):F1} MB) exceeds the maximum allowed size of 50 MB." });

            var allowedContentTypes = new[] { "application/pdf", "image/jpeg", "image/png", "image/tiff" };
            var contentType = file.ContentType?.ToLowerInvariant() ?? "";
            if (!allowedContentTypes.Contains(contentType))
                return BadRequest(new { error = $"File type '{file.ContentType}' is not allowed. Accepted types: PDF, JPEG, PNG, TIFF." });
        }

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
        [FromQuery] DocumentDirection? direction = null,
        [FromQuery] string? search = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _documentService.GetListAsync(page, pageSize, direction, search);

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
    /// Replaces page 1 of the document PDF with an uploaded file (scanned signed page).
    /// Creates a new document version with the replacement.
    /// </summary>
    [HttpPost("{id:guid}/replace-page1")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReplacePage1(Guid id, [FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        if (!document.Versions.Any())
            return BadRequest("Document has no file versions.");

        // Get latest version file
        var latestVersion = document.Versions.OrderByDescending(v => v.VersionNumber).First();
        var pdfStream = await _fileStorageService.GetFileAsync(latestVersion.FilePath);

        // Replace page 1
        await using var uploadStream = file.OpenReadStream();
        var replacedPdf = await _pdfService.ReplacePageOneAsync(pdfStream, uploadStream);

        // Save as new version
        var createdBy = User.Identity?.Name ?? "system";
        var newVersion = await _documentService.AddVersionAsync(
            id, replacedPdf, latestVersion.FileName, "application/pdf", createdBy);

        // Add timeline entry
        var db = HttpContext.RequestServices.GetRequiredService<EcsFileNet.Server.Data.EcsFileNetDbContext>();
        db.TimelineEntries.Add(new EcsFileNet.Shared.Models.TimelineEntry
        {
            DocumentId = id,
            EntryType = EcsFileNet.Shared.Models.TimelineEntryType.PageReplaced,
            Content = $"Page 1 replaced with re-scanned version (v{newVersion.VersionNumber})",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        });
        await db.SaveChangesAsync();

        return Ok(new { newVersion.VersionNumber, newVersion.FileName, newVersion.FileSize });
    }

    /// <summary>
    /// Extracts and returns page 1 of the document PDF as a separate single-page PDF.
    /// </summary>
    [HttpGet("{id:guid}/page1")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPage1(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null || !document.Versions.Any())
            return NotFound();

        var latestVersion = document.Versions.OrderByDescending(v => v.VersionNumber).First();

        try
        {
            var pdfStream = await _fileStorageService.GetFileAsync(latestVersion.FilePath);
            var page1Stream = await _pdfService.ExtractPageOneAsync(pdfStream);
            return File(page1Stream, "application/pdf");
        }
        catch (FileNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Approves a Draft outgoing document (Admin only).
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> Approve(Guid id, [FromBody] ApproveDocumentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var result = await _documentService.ApproveAsync(id, request.Comment, userId);
            return Ok(DocumentDto.FromEntity(result));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Rejects a Draft or Approved outgoing document (Admin only).
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> Reject(Guid id, [FromBody] RejectDocumentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var result = await _documentService.RejectAsync(id, request.Comment, userId);
            return Ok(DocumentDto.FromEntity(result));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Resubmits a Rejected document back to Draft for review.
    /// </summary>
    [HttpPost("{id:guid}/resubmit")]
    [Authorize]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> Resubmit(Guid id)
    {
        try
        {
            var userId = User.Identity?.Name ?? "system";
            var result = await _documentService.ResubmitAsync(id, userId);
            return Ok(DocumentDto.FromEntity(result));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Marks an Approved document as Sent with optional delivery details.
    /// </summary>
    [HttpPost("{id:guid}/send")]
    [Authorize]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> MarkAsSent(Guid id, [FromBody] MarkAsSentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var result = await _documentService.MarkAsSentAsync(id, request.SentDate, request.DeliveryMethod, request.Notes, userId);
            return Ok(DocumentDto.FromEntity(result));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Gets documents pending admin review (Draft outgoing/internal documents).
    /// </summary>
    [HttpGet("pending-review")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(DocumentListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DocumentListResponse>> GetPendingReview(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _documentService.GetPendingReviewAsync(page, pageSize);

        var response = new DocumentListResponse
        {
            Items = items.Select(DocumentDto.FromEntity).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return Ok(response);
    }

    // ── Document Linking Endpoints ──────────────────────────────────────

    /// <summary>
    /// Sets the Response To link for a document (reply-to another document).
    /// Auto-threads into the target's primary topic.
    /// </summary>
    [HttpPost("{id:guid}/response-to")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetResponseTo(Guid id, [FromBody] LinkDocumentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            await _documentLinkService.SetResponseToAsync(id, request.TargetDocumentId, userId);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Clears the Response To link for a document.
    /// </summary>
    [HttpDelete("{id:guid}/response-to")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ClearResponseTo(Guid id)
    {
        try
        {
            var userId = User.Identity?.Name ?? "system";
            await _documentLinkService.ClearResponseToAsync(id, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Adds a reference from this document to another.
    /// </summary>
    [HttpPost("{id:guid}/references")]
    [ProducesResponseType(typeof(DocumentReferenceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentReferenceDto>> AddReference(Guid id, [FromBody] LinkDocumentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var result = await _documentLinkService.AddReferenceAsync(id, request.TargetDocumentId, userId);
            return Created("", result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Removes a reference from this document to another.
    /// </summary>
    [HttpDelete("{id:guid}/references/{targetId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveReference(Guid id, Guid targetId)
    {
        try
        {
            var userId = User.Identity?.Name ?? "system";
            await _documentLinkService.RemoveReferenceAsync(id, targetId, userId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Gets outgoing and incoming references for a document.
    /// </summary>
    [HttpGet("{id:guid}/references")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReferences(Guid id)
    {
        var outgoing = await _documentLinkService.GetReferencesAsync(id);
        var incoming = await _documentLinkService.GetReferencedByAsync(id);
        return Ok(new { outgoing, incoming });
    }

    /// <summary>
    /// Searches documents for linking by reference number, barcode, or subject.
    /// </summary>
    [HttpGet("search-for-linking")]
    [ProducesResponseType(typeof(List<DocumentReferenceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DocumentReferenceDto>>> SearchForLinking(
        [FromQuery] string query,
        [FromQuery] Guid excludeId)
    {
        var results = await _documentLinkService.SearchDocumentsForLinkingAsync(query, excludeId);
        return Ok(results);
    }

    // ── Barcode Endpoints ────────────────────────────────────────────

    /// <summary>
    /// Returns the barcode label PNG image for a document.
    /// </summary>
    [HttpGet("{id:guid}/barcode-label")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBarcodeLabel(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        var labelBytes = _barcodeService.GenerateLabel(
            document.Barcode, document.ReferenceNumber, document.ReceivedDate.ToString("yyyy-MM-dd"));

        return File(labelBytes, "image/png");
    }

    /// <summary>
    /// Stamps the barcode onto page 1 of the document's latest PDF version.
    /// Creates a new version and records a timeline entry.
    /// </summary>
    [HttpPost("{id:guid}/stamp-barcode")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StampBarcode(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        if (!document.Versions.Any())
            return BadRequest(new { error = "Document has no file versions." });

        var latestVersion = document.Versions.OrderByDescending(v => v.VersionNumber).First();

        var labelImage = _barcodeService.GenerateLabel(
            document.Barcode, document.ReferenceNumber, document.ReceivedDate.ToString("yyyy-MM-dd"));

        var pdfStream = await _fileStorageService.GetFileAsync(latestVersion.FilePath);
        // Default position: top-right, 40% width, 3:1 aspect
        await using var stampedPdf = await _pdfService.StampBarcodeAsync(pdfStream, labelImage, 0.57, 0.03, 0.40, 0.133);

        var createdBy = User.Identity?.Name ?? "system";
        var newVersion = await _documentService.AddVersionAsync(id, stampedPdf, latestVersion.FileName, "application/pdf", createdBy);

        // Record timeline entry
        var db = HttpContext.RequestServices.GetRequiredService<EcsFileNet.Server.Data.EcsFileNetDbContext>();
        db.TimelineEntries.Add(new EcsFileNet.Shared.Models.TimelineEntry
        {
            DocumentId = id,
            EntryType = EcsFileNet.Shared.Models.TimelineEntryType.BarcodeStamped,
            Content = $"Barcode stamped on page 1 (v{newVersion.VersionNumber})",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        });
        await db.SaveChangesAsync();

        return Ok(new { newVersion.VersionNumber, newVersion.FileName, newVersion.FileSize });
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
