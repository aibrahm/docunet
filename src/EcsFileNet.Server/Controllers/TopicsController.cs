using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for topic CRUD operations and document tagging.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TopicsController : ControllerBase
{
    private readonly ITopicService _topicService;
    private readonly IDocumentService _documentService;

    public TopicsController(ITopicService topicService, IDocumentService documentService)
    {
        _topicService = topicService;
        _documentService = documentService;
    }

    /// <summary>
    /// Gets a paginated list of topics with optional search by name.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(TopicListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TopicListResponse>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _topicService.GetListAsync(page, pageSize, search);

        var response = new TopicListResponse
        {
            Items = items.Select(t => TopicDto.FromEntity(t)).ToList(),
            TotalCount = totalCount
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets a single topic by ID with document count.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TopicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopicDto>> GetById(int id)
    {
        var topic = await _topicService.GetByIdAsync(id);
        if (topic == null)
            return NotFound();

        return Ok(TopicDto.FromEntity(topic));
    }

    /// <summary>
    /// Creates a new topic (Admin only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(TopicDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TopicDto>> Create([FromBody] CreateTopicRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var topic = await _topicService.CreateAsync(request.Name, request.Description, userId);
            return CreatedAtAction(nameof(GetById), new { id = topic.Id }, TopicDto.FromEntity(topic));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Updates a topic (Admin only).
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(TopicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TopicDto>> Update(int id, [FromBody] UpdateTopicRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = User.Identity?.Name ?? "system";
            var topic = await _topicService.UpdateAsync(id, request.Name, request.Description, userId);
            return Ok(TopicDto.FromEntity(topic));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Deletes a topic (Admin only). Fails if documents are tagged with it.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _topicService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Lists documents tagged with a topic (paginated).
    /// </summary>
    [HttpGet("{id:int}/documents")]
    [ProducesResponseType(typeof(TopicDocumentListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopicDocumentListResponse>> GetDocuments(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var topic = await _topicService.GetByIdAsync(id);
        if (topic == null)
            return NotFound();

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        // Get document IDs from topic tags, then load documents
        var documentIds = topic.DocumentTags
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(dt => dt.DocumentId)
            .ToList();

        var documents = new List<DocumentDto>();
        foreach (var docId in documentIds)
        {
            var doc = await _documentService.GetByIdAsync(docId);
            if (doc != null)
                documents.Add(DocumentDto.FromEntity(doc));
        }

        return Ok(new TopicDocumentListResponse
        {
            Items = documents,
            TotalCount = topic.DocumentTags.Count
        });
    }

    /// <summary>
    /// Tags a document with a topic.
    /// </summary>
    [HttpPost("/api/documents/{documentId:guid}/topics/{topicId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> TagDocument(Guid documentId, int topicId)
    {
        var added = await _topicService.TagDocumentAsync(documentId, topicId);
        if (!added)
            return Conflict(new { error = "Document is already tagged with this topic." });

        return Ok();
    }

    /// <summary>
    /// Untags a document from a topic.
    /// </summary>
    [HttpDelete("/api/documents/{documentId:guid}/topics/{topicId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UntagDocument(Guid documentId, int topicId)
    {
        var removed = await _topicService.UntagDocumentAsync(documentId, topicId);
        if (!removed)
            return NotFound();

        return Ok();
    }
}

/// <summary>
/// Response DTO for paginated topic list.
/// </summary>
public class TopicListResponse
{
    public List<TopicDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

/// <summary>
/// Response DTO for paginated document list within a topic.
/// </summary>
public class TopicDocumentListResponse
{
    public List<DocumentDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}
