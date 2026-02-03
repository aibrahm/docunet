using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using System.Security.Claims;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// API controller for document signature operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SignaturesController : ControllerBase
{
    private readonly ISignatureService _signatureService;

    public SignaturesController(ISignatureService signatureService)
    {
        _signatureService = signatureService;
    }

    /// <summary>
    /// Gets all signatures for a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <returns>List of signatures ordered by OrderIndex</returns>
    [HttpGet("document/{documentId:guid}")]
    public async Task<ActionResult<IReadOnlyList<DocumentSignatureDto>>> GetSignatures(Guid documentId)
    {
        var signatures = await _signatureService.GetSignaturesAsync(documentId);
        return Ok(signatures);
    }

    /// <summary>
    /// Gets a single signature by ID.
    /// </summary>
    /// <param name="signatureId">The signature ID</param>
    /// <returns>The signature if found</returns>
    [HttpGet("{signatureId:guid}")]
    public async Task<ActionResult<DocumentSignatureDto>> GetSignature(Guid signatureId)
    {
        var signature = await _signatureService.GetSignatureAsync(signatureId);
        if (signature == null)
        {
            return NotFound();
        }
        return Ok(signature);
    }

    /// <summary>
    /// Gets a summary of signature status for a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <returns>Signature summary including counts and next pending signature</returns>
    [HttpGet("document/{documentId:guid}/summary")]
    public async Task<ActionResult<SignatureSummaryDto>> GetSummary(Guid documentId)
    {
        var summary = await _signatureService.GetSignatureSummaryAsync(documentId);
        return Ok(summary);
    }

    /// <summary>
    /// Gets all pending signatures for the current user.
    /// </summary>
    /// <returns>List of pending signatures assigned to the current user</returns>
    [HttpGet("pending")]
    public async Task<ActionResult<IReadOnlyList<DocumentSignatureDto>>> GetPendingForCurrentUser()
    {
        var username = GetCurrentUsername();
        var signatures = await _signatureService.GetPendingSignaturesForUserAsync(username);
        return Ok(signatures);
    }

    /// <summary>
    /// Creates a new signature requirement on a document.
    /// </summary>
    /// <param name="documentId">The document ID</param>
    /// <param name="request">The signature requirement data</param>
    /// <returns>The created signature requirement</returns>
    [HttpPost("document/{documentId:guid}")]
    public async Task<ActionResult<DocumentSignatureDto>> CreateSignature(
        Guid documentId,
        [FromBody] CreateSignatureRequest request)
    {
        try
        {
            var (username, displayName) = GetCurrentUser();
            var signature = await _signatureService.CreateSignatureRequirementAsync(
                documentId, request, username, displayName);

            return CreatedAtAction(nameof(GetSignature), new { signatureId = signature.Id }, signature);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Captures a signature (signs the document).
    /// </summary>
    /// <param name="signatureId">The signature ID</param>
    /// <param name="request">The signature capture data including image</param>
    /// <returns>The updated signature</returns>
    [HttpPost("{signatureId:guid}/sign")]
    public async Task<ActionResult<DocumentSignatureDto>> CaptureSignature(
        Guid signatureId,
        [FromBody] CaptureSignatureRequest request)
    {
        try
        {
            var username = GetCurrentUsername();
            var signature = await _signatureService.CaptureSignatureAsync(signatureId, request, username);
            return Ok(signature);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Rejects a signature request.
    /// </summary>
    /// <param name="signatureId">The signature ID</param>
    /// <param name="request">The rejection reason</param>
    /// <returns>The updated signature</returns>
    [HttpPost("{signatureId:guid}/reject")]
    public async Task<ActionResult<DocumentSignatureDto>> RejectSignature(
        Guid signatureId,
        [FromBody] RejectSignatureRequest request)
    {
        try
        {
            var username = GetCurrentUsername();
            var signature = await _signatureService.RejectSignatureAsync(signatureId, request, username);
            return Ok(signature);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Reassigns a signature to a different user.
    /// </summary>
    /// <param name="signatureId">The signature ID</param>
    /// <param name="request">The reassignment data</param>
    /// <returns>The updated signature</returns>
    [HttpPut("{signatureId:guid}/reassign")]
    public async Task<ActionResult<DocumentSignatureDto>> ReassignSignature(
        Guid signatureId,
        [FromBody] ReassignSignatureRequest request)
    {
        try
        {
            var username = GetCurrentUsername();
            var signature = await _signatureService.ReassignSignatureAsync(signatureId, request, username);
            return Ok(signature);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a signature requirement. Cannot delete signed signatures.
    /// </summary>
    /// <param name="signatureId">The signature ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{signatureId:guid}")]
    public async Task<IActionResult> DeleteSignature(Guid signatureId)
    {
        try
        {
            await _signatureService.DeleteSignatureAsync(signatureId);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private string GetCurrentUsername()
    {
        return User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? "unknown";
    }

    private (string Username, string DisplayName) GetCurrentUser()
    {
        var username = GetCurrentUsername();
        var displayName = User.FindFirst("display_name")?.Value
            ?? User.FindFirst(ClaimTypes.GivenName)?.Value
            ?? username;
        return (username, displayName);
    }
}
