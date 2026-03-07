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
[Authorize(Roles = "Admin")]
public class SourceEntitiesController : ControllerBase
{
    private readonly ISourceEntityService _sourceEntityService;

    public SourceEntitiesController(ISourceEntityService sourceEntityService)
    {
        _sourceEntityService = sourceEntityService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SourceEntityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SourceEntityDto>>> GetAll([FromQuery] bool activeOnly = true)
    {
        var entities = activeOnly
            ? await _sourceEntityService.GetActiveAsync()
            : await _sourceEntityService.GetAllAsync();

        return Ok(entities.Select(e => new SourceEntityDto(e.Id, e.Name, e.IsActive)));
    }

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
        return Ok(new SourceEntityDto(entity.Id, entity.Name, entity.IsActive));
    }

    [HttpPost]
    [ProducesResponseType(typeof(SourceEntityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SourceEntityDto>> Create([FromBody] CreateSourceEntityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        var entity = await _sourceEntityService.CreateAsync(request.Name);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new SourceEntityDto(entity.Id, entity.Name, entity.IsActive));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SourceEntityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceEntityDto>> Update(int id, [FromBody] UpdateSourceEntityRequest request)
    {
        try
        {
            var entity = await _sourceEntityService.UpdateAsync(id, request.Name, request.IsActive);
            return Ok(new SourceEntityDto(entity.Id, entity.Name, entity.IsActive));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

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
}
