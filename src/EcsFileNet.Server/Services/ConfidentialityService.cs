using System.Security.Claims;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Filters document visibility based on the user's role and the document's confidentiality level.
///
/// Current rules (Phase 2 foundation):
///   Public / Internal  -> all authenticated users
///   Confidential       -> Admin only (TODO: add explicit clerk authorization via UserDocumentAccess table)
///   Secret             -> Admin only
///   TopSecret          -> Admin only (TODO: add per-document permission grants)
/// </summary>
public class ConfidentialityService : IConfidentialityService
{
    public IQueryable<Document> FilterByConfidentiality(IQueryable<Document> query, ClaimsPrincipal user)
    {
        if (user.IsInRole("Admin"))
            return query; // Admin sees everything

        // Non-admin: only Public and Internal
        return query.Where(d =>
            d.Confidentiality == ConfidentialityLevel.Public ||
            d.Confidentiality == ConfidentialityLevel.Internal);
    }

    public bool CanUserAccessDocument(Document document, ClaimsPrincipal user)
    {
        if (user.IsInRole("Admin"))
            return true;

        return document.Confidentiality == ConfidentialityLevel.Public ||
               document.Confidentiality == ConfidentialityLevel.Internal;
    }

    public ConfidentialityLevel GetMaxAccessLevel(ClaimsPrincipal user)
    {
        if (user.IsInRole("Admin"))
            return ConfidentialityLevel.TopSecret;

        return ConfidentialityLevel.Internal;
    }
}
