using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for SourceEntity (organization lookup) CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SourceEntitiesController : ControllerBase
{
    private readonly ISourceEntityService _sourceEntityService;

    public SourceEntitiesController(ISourceEntityService sourceEntityService)
    {
        _sourceEntityService = sourceEntityService;
    }

    /// <summary>
    /// Gets all source entities, optionally filtering to active only.
    /// </summary>
    /// <param name="activeOnly">If true (default), returns only active entities.</param>
    /// <returns>List of source entities.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SourceEntityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SourceEntityDto>>> GetAll([FromQuery] bool activeOnly = true)
    {
        var entities = activeOnly
            ? await _sourceEntityService.GetActiveAsync()
            : await _sourceEntityService.GetAllAsync();

        return Ok(entities.Select(MapToDto));
    }

    /// <summary>
    /// Gets a source entity by ID.
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    /// <returns>The source entity if found.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SourceEntityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceEntityDto>> GetById(int id)
    {
        var entity = await _sourceEntityService.GetByIdAsync(id);
        if (entity == null)
        {
            return NotFound();
        }
        return Ok(MapToDto(entity));
    }

    /// <summary>
    /// Creates a new source entity.
    /// </summary>
    /// <param name="request">The create request.</param>
    /// <returns>The created source entity.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SourceEntityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SourceEntityDto>> Create([FromBody] CreateSourceEntityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        var entity = await _sourceEntityService.CreateAsync(
            request.Name,
            request.NameEn,
            request.Code,
            request.DisplayOrder);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MapToDto(entity));
    }

    /// <summary>
    /// Updates an existing source entity.
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    /// <param name="request">The update request with fields to update.</param>
    /// <returns>The updated source entity.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SourceEntityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceEntityDto>> Update(int id, [FromBody] UpdateSourceEntityRequest request)
    {
        try
        {
            var entity = await _sourceEntityService.UpdateAsync(
                id,
                request.Name,
                request.NameEn,
                request.Code,
                request.IsActive,
                request.DisplayOrder);

            return Ok(MapToDto(entity));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Soft deletes a source entity (sets IsActive = false).
    /// </summary>
    /// <param name="id">The source entity ID.</param>
    /// <returns>No content if successful.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _sourceEntityService.DeleteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    private static SourceEntityDto MapToDto(Shared.Models.SourceEntity entity)
    {
        return new SourceEntityDto(
            entity.Id,
            entity.Name,
            entity.NameEn,
            entity.Code,
            entity.IsActive,
            entity.DisplayOrder);
    }
}
