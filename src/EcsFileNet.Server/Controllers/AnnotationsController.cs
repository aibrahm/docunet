using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using System.Security.Claims;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// API controller for document annotation operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnnotationsController : ControllerBase
{
    private readonly IAnnotationService _annotationService;

    public AnnotationsController(IAnnotationService annotationService)
    {
        _annotationService = annotationService;
    }

    /// <summary>
    /// Gets all annotations for a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <returns>List of annotations</returns>
    [HttpGet("document/{documentId:guid}")]
    public async Task<ActionResult<IEnumerable<DocumentAnnotationDto>>> GetAnnotations(Guid documentId)
    {
        var annotations = await _annotationService.GetAnnotationsAsync(documentId);
        return Ok(annotations);
    }

    /// <summary>
    /// Gets annotations for a specific page of a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <param name="pageNumber">The page number (1-based)</param>
    /// <returns>List of annotations for the page</returns>
    [HttpGet("document/{documentId:guid}/page/{pageNumber:int}")]
    public async Task<ActionResult<IEnumerable<DocumentAnnotationDto>>> GetAnnotationsForPage(
        Guid documentId, int pageNumber)
    {
        var annotations = await _annotationService.GetAnnotationsForPageAsync(documentId, pageNumber);
        return Ok(annotations);
    }

    /// <summary>
    /// Gets a single annotation by ID.
    /// </summary>
    /// <param name="annotationId">The annotation ID</param>
    /// <returns>The annotation if found</returns>
    [HttpGet("{annotationId:guid}")]
    public async Task<ActionResult<DocumentAnnotationDto>> GetAnnotation(Guid annotationId)
    {
        var annotation = await _annotationService.GetAnnotationAsync(annotationId);
        if (annotation == null)
        {
            return NotFound($"Annotation with ID {annotationId} not found");
        }
        return Ok(annotation);
    }

    /// <summary>
    /// Creates a new annotation on a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <param name="request">The annotation data</param>
    /// <returns>The created annotation</returns>
    [HttpPost("document/{documentId:guid}")]
    public async Task<ActionResult<DocumentAnnotationDto>> CreateAnnotation(
        Guid documentId, [FromBody] CreateAnnotationRequest request)
    {
        var (username, displayName) = GetCurrentUser();

        try
        {
            var annotation = await _annotationService.CreateAnnotationAsync(
                documentId, request, username, displayName);
            return CreatedAtAction(
                nameof(GetAnnotation),
                new { annotationId = annotation.Id },
                annotation);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Updates an existing annotation.
    /// </summary>
    /// <param name="annotationId">The annotation ID</param>
    /// <param name="request">The update data</param>
    /// <returns>The updated annotation</returns>
    [HttpPut("{annotationId:guid}")]
    public async Task<ActionResult<DocumentAnnotationDto>> UpdateAnnotation(
        Guid annotationId, [FromBody] UpdateAnnotationRequest request)
    {
        var (username, _) = GetCurrentUser();

        try
        {
            var annotation = await _annotationService.UpdateAnnotationAsync(
                annotationId, request, username);
            return Ok(annotation);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes an annotation.
    /// </summary>
    /// <param name="annotationId">The annotation ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{annotationId:guid}")]
    public async Task<IActionResult> DeleteAnnotation(Guid annotationId)
    {
        try
        {
            await _annotationService.DeleteAnnotationAsync(annotationId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    private (string Username, string DisplayName) GetCurrentUser()
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value
            ?? username;
        return (username, displayName);
    }
}
