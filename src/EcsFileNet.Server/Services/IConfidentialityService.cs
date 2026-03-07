using System.Security.Claims;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Filters document queries based on user confidentiality access level.
/// </summary>
public interface IConfidentialityService
{
    /// <summary>
    /// Filters an IQueryable of documents to only those the user is allowed to see.
    /// </summary>
    IQueryable<Document> FilterByConfidentiality(IQueryable<Document> query, ClaimsPrincipal user);

    /// <summary>
    /// Checks whether a specific user can access a specific document.
    /// </summary>
    bool CanUserAccessDocument(Document document, ClaimsPrincipal user);

    /// <summary>
    /// Returns the maximum confidentiality level the user is permitted to view.
    /// </summary>
    ConfidentialityLevel GetMaxAccessLevel(ClaimsPrincipal user);
}
