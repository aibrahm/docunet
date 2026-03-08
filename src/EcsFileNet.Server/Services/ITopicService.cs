using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Service interface for topic CRUD operations, auto-creation from document subject,
/// and document tagging/untagging.
/// </summary>
public interface ITopicService
{
    /// <summary>
    /// Gets a topic by its ID with Documents and LinkedTopics loaded, or null.
    /// </summary>
    Task<Topic?> GetByIdAsync(int id);

    /// <summary>
    /// Gets a paginated list of topics with optional search by name.
    /// Ordered by Name ascending. Includes document count per topic.
    /// </summary>
    Task<(List<Topic> Items, int TotalCount)> GetListAsync(int page, int pageSize, string? search = null);

    /// <summary>
    /// Creates a topic manually. Validates name uniqueness (case-insensitive).
    /// </summary>
    Task<Topic> CreateAsync(string name, string? description, string userId);

    /// <summary>
    /// Updates a topic's name and description. Validates name uniqueness (exclude self).
    /// </summary>
    Task<Topic> UpdateAsync(int id, string name, string? description, string userId);

    /// <summary>
    /// Deletes a topic. Only allowed if no documents are tagged with it.
    /// Throws InvalidOperationException if documents exist.
    /// </summary>
    Task DeleteAsync(int id);

    /// <summary>
    /// Auto-creation method: finds or creates a topic from a document subject.
    /// Trims subject to max 500 chars. Reuses existing topic with same name (case-insensitive).
    /// </summary>
    Task<Topic> GetOrCreateFromSubjectAsync(string subject, string userId);

    /// <summary>
    /// Adds a DocumentTopicTag if not already exists.
    /// Returns true if added, false if already tagged.
    /// </summary>
    Task<bool> TagDocumentAsync(Guid documentId, int topicId);

    /// <summary>
    /// Removes a DocumentTopicTag.
    /// Returns true if removed, false if not found.
    /// </summary>
    Task<bool> UntagDocumentAsync(Guid documentId, int topicId);

    /// <summary>
    /// Returns the list of topics tagged on a document.
    /// </summary>
    Task<List<Topic>> GetDocumentTopicsAsync(Guid documentId);
}
