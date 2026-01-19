namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Type of relationship between two linked documents.
/// </summary>
public enum LinkType
{
    /// <summary>
    /// General related document.
    /// </summary>
    Related = 0,

    /// <summary>
    /// Document references another.
    /// </summary>
    Reference = 1,

    /// <summary>
    /// Document replaces/supersedes another.
    /// </summary>
    Supersedes = 2,

    /// <summary>
    /// Document is an attachment to another.
    /// </summary>
    Attachment = 3
}
