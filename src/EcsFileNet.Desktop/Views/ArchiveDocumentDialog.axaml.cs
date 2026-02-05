using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for archiving a document with reason and retention policy.
/// </summary>
public partial class ArchiveDocumentDialog : Window
{
    private readonly string _documentSubject;

    /// <summary>
    /// The archive request result, or null if cancelled.
    /// </summary>
    public ArchiveDocumentRequest? Result { get; private set; }

    /// <summary>
    /// Parameterless constructor for design-time support.
    /// </summary>
    public ArchiveDocumentDialog()
    {
        InitializeComponent();
        _documentSubject = string.Empty;
    }

    /// <summary>
    /// Creates a new archive document dialog for the specified document.
    /// </summary>
    /// <param name="documentSubject">The document subject to display.</param>
    /// <param name="documentReference">The document reference number.</param>
    public ArchiveDocumentDialog(string documentSubject, string documentReference) : this()
    {
        _documentSubject = documentSubject;
        DocumentSubjectText.Text = $"{documentReference} - {documentSubject}";
    }

    private void OnArchiveClick(object? sender, RoutedEventArgs e)
    {
        var reason = string.IsNullOrWhiteSpace(ReasonBox.Text) ? null : ReasonBox.Text.Trim();
        var retentionMonths = (int?)RetentionMonthsUpDown.Value ?? 60;

        Result = new ArchiveDocumentRequest(reason, retentionMonths);
        Close(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close(false);
    }
}
