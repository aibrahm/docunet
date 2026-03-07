namespace EcsFileNet.Shared.Models;

/// <summary>
/// Confidentiality classification for documents.
/// </summary>
public enum ConfidentialityLevel
{
    Public = 0,
    Internal = 1,
    Confidential = 2,
    Secret = 3,
    TopSecret = 4
}
