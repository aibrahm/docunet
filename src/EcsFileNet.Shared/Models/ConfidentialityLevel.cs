namespace EcsFileNet.Shared.Models;

/// <summary>
/// Confidentiality classification for documents.
/// </summary>
public enum ConfidentialityLevel
{
    Public = 0,         // عام
    Internal = 1,       // داخلي
    Confidential = 2,   // سري
    TopSecret = 3       // سري للغاية
}
