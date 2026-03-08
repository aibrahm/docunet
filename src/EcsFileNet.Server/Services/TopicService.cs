using EcsFileNet.Server.Data;
using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Topic service with CRUD operations, auto-creation from document subject,
/// and document tagging/untagging.
/// </summary>
public class TopicService : ITopicService
{
    private readonly EcsFileNetDbContext _db;

    public TopicService(EcsFileNetDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<Topic?> GetByIdAsync(int id)
    {
        return await _db.Topics
            .Include(t => t.DocumentTags)
            .Include(t => t.LinkedTopics)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <inheritdoc />
    public async Task<(List<Topic> Items, int TotalCount)> GetListAsync(int page, int pageSize, string? search = null)
    {
        var query = _db.Topics
            .Include(t => t.DocumentTags)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(searchLower));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<Topic> CreateAsync(string name, string? description, string userId)
    {
        // Validate name uniqueness (case-insensitive)
        var nameLower = name.ToLower();
        var exists = await _db.Topics.AnyAsync(t => t.Name.ToLower() == nameLower);
        if (exists)
            throw new InvalidOperationException($"A topic with the name '{name}' already exists.");

        var topic = new Topic
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            AutoCreated = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _db.Topics.Add(topic);
        await _db.SaveChangesAsync();

        return topic;
    }

    /// <inheritdoc />
    public async Task<Topic> UpdateAsync(int id, string name, string? description, string userId)
    {
        var topic = await _db.Topics.FindAsync(id)
            ?? throw new KeyNotFoundException($"Topic with ID {id} not found.");

        // Validate name uniqueness (exclude self, case-insensitive)
        var nameLower = name.ToLower();
        var duplicate = await _db.Topics.AnyAsync(t => t.Id != id && t.Name.ToLower() == nameLower);
        if (duplicate)
            throw new InvalidOperationException($"A topic with the name '{name}' already exists.");

        topic.Name = name.Trim();
        topic.Description = description?.Trim();

        await _db.SaveChangesAsync();

        return topic;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var topic = await _db.Topics.FindAsync(id)
            ?? throw new KeyNotFoundException($"Topic with ID {id} not found.");

        var hasDocuments = await _db.DocumentTopicTags.AnyAsync(dt => dt.TopicId == id);
        if (hasDocuments)
            throw new InvalidOperationException("Cannot delete topic that has documents tagged with it.");

        _db.Topics.Remove(topic);
        await _db.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task<Topic> GetOrCreateFromSubjectAsync(string subject, string userId)
    {
        // Trim subject to max 500 chars
        var topicName = subject.Trim();
        if (topicName.Length > 500)
            topicName = topicName[..500];

        // Look for existing topic with same name (case-insensitive)
        var nameLower = topicName.ToLower();
        var existing = await _db.Topics.FirstOrDefaultAsync(t => t.Name.ToLower() == nameLower);
        if (existing != null)
            return existing;

        // Create new topic
        var topic = new Topic
        {
            Name = topicName,
            AutoCreated = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _db.Topics.Add(topic);
        await _db.SaveChangesAsync();

        return topic;
    }

    /// <inheritdoc />
    public async Task<bool> TagDocumentAsync(Guid documentId, int topicId)
    {
        var exists = await _db.DocumentTopicTags
            .AnyAsync(dt => dt.DocumentId == documentId && dt.TopicId == topicId);

        if (exists)
            return false;

        _db.DocumentTopicTags.Add(new DocumentTopicTag
        {
            DocumentId = documentId,
            TopicId = topicId
        });

        await _db.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> UntagDocumentAsync(Guid documentId, int topicId)
    {
        var tag = await _db.DocumentTopicTags
            .FirstOrDefaultAsync(dt => dt.DocumentId == documentId && dt.TopicId == topicId);

        if (tag == null)
            return false;

        _db.DocumentTopicTags.Remove(tag);
        await _db.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<List<Topic>> GetDocumentTopicsAsync(Guid documentId)
    {
        return await _db.DocumentTopicTags
            .Where(dt => dt.DocumentId == documentId)
            .Select(dt => dt.Topic)
            .ToListAsync();
    }
}
