namespace EcsFileNet.Shared.Models;

/// <summary>
/// Types of document annotations.
/// </summary>
public enum AnnotationType
{
    /// <summary>
    /// Highlighted text region.
    /// </summary>
    Highlight = 0,

    /// <summary>
    /// Note/comment annotation.
    /// </summary>
    Note = 1,

    /// <summary>
    /// Rectangle/box annotation.
    /// </summary>
    Rectangle = 2,

    /// <summary>
    /// Underlined text region.
    /// </summary>
    Underline = 3,

    /// <summary>
    /// Strikethrough text region.
    /// </summary>
    Strikethrough = 4
}
