using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for document CRUD operations, versions, and attachments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    /// <summary>
    /// Gets all documents ordered by creation date descending.
    /// </summary>
    /// <returns>List of all documents.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DocumentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetAll()
    {
        var documents = await _documentService.GetAllAsync();
        return Ok(documents.Select(DocumentDto.FromEntity));
    }

    /// <summary>
    /// Gets a document by ID.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <returns>The document if found.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> GetById(Guid id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
        {
            return NotFound();
        }
        return Ok(DocumentDto.FromEntity(document));
    }

    /// <summary>
    /// Gets child documents (replies) for a parent document.
    /// </summary>
    /// <param name="id">The parent document ID.</param>
    /// <returns>List of child documents.</returns>
    [HttpGet("{id:guid}/children")]
    [ProducesResponseType(typeof(IEnumerable<DocumentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentDto>>> GetChildren(Guid id)
    {
        var children = await _documentService.GetByParentIdAsync(id);
        return Ok(children.Select(DocumentDto.FromEntity));
    }

    /// <summary>
    /// Creates a new document with auto-generated reference number.
    /// </summary>
    /// <param name="request">The create request.</param>
    /// <returns>The created document.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DocumentDto>> Create([FromBody] CreateDocumentRequest request)
    {
        try
        {
            var document = await _documentService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = document.Id }, DocumentDto.FromEntity(document));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Updates an existing document.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <param name="request">The update request with fields to update.</param>
    /// <returns>The updated document.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentDto>> Update(Guid id, [FromBody] UpdateDocumentRequest request)
    {
        try
        {
            var document = await _documentService.UpdateAsync(id, request);
            return Ok(DocumentDto.FromEntity(document));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Deletes a document and all associated files.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _documentService.DeleteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Gets all versions for a document ordered by version number.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <returns>List of document versions.</returns>
    [HttpGet("{id:guid}/versions")]
    [ProducesResponseType(typeof(IEnumerable<DocumentVersionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentVersionDto>>> GetVersions(Guid id)
    {
        var versions = await _documentService.GetVersionsAsync(id);
        return Ok(versions.Select(DocumentVersionDto.FromEntity));
    }

    /// <summary>
    /// Adds a new version to an existing document.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <param name="file">The file to upload.</param>
    /// <returns>The created version.</returns>
    [HttpPost("{id:guid}/versions")]
    [ProducesResponseType(typeof(DocumentVersionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentVersionDto>> AddVersion(Guid id, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        try
        {
            using var stream = file.OpenReadStream();
            var version = await _documentService.AddVersionAsync(id, stream, file.FileName);
            return CreatedAtAction(nameof(GetVersions), new { id }, DocumentVersionDto.FromEntity(version));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Gets all attachments for a document.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <returns>List of attachments.</returns>
    [HttpGet("{id:guid}/attachments")]
    [ProducesResponseType(typeof(IEnumerable<AttachmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetAttachments(Guid id)
    {
        var attachments = await _documentService.GetAttachmentsAsync(id);
        return Ok(attachments.Select(AttachmentDto.FromEntity));
    }

    /// <summary>
    /// Adds an attachment to a document.
    /// </summary>
    /// <param name="id">The document ID.</param>
    /// <param name="file">The file to upload.</param>
    /// <param name="description">Optional description for the attachment.</param>
    /// <returns>The created attachment.</returns>
    [HttpPost("{id:guid}/attachments")]
    [ProducesResponseType(typeof(AttachmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttachmentDto>> AddAttachment(Guid id, IFormFile file, [FromForm] string? description)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        try
        {
            using var stream = file.OpenReadStream();
            var attachment = await _documentService.AddAttachmentAsync(id, stream, file.FileName, description);
            return CreatedAtAction(nameof(GetAttachments), new { id }, AttachmentDto.FromEntity(attachment));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Deletes an attachment and its file.
    /// </summary>
    /// <param name="attachmentId">The attachment ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("attachments/{attachmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAttachment(Guid attachmentId)
    {
        try
        {
            await _documentService.DeleteAttachmentAsync(attachmentId);
            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Generates a new reference number for the current year.
    /// </summary>
    /// <param name="isOutgoing">True for outgoing (و), false for incoming (ص).</param>
    /// <returns>The generated reference number.</returns>
    [HttpGet("reference-number")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public async Task<ActionResult<string>> GenerateReferenceNumber([FromQuery] bool isOutgoing)
    {
        var referenceNumber = await _documentService.GenerateReferenceNumberAsync(isOutgoing);
        return Ok(referenceNumber);
    }
}
