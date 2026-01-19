using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the Link Document dialog, allowing users to search and link documents manually.
/// </summary>
public partial class LinkDocumentDialogViewModel : ObservableObject
{
    private readonly Guid _sourceDocumentId;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Document> _searchResults = new();

    [ObservableProperty]
    private Document? _selectedDocument;

    [ObservableProperty]
    private LinkType _selectedLinkType = LinkType.Related;

    [ObservableProperty]
    private bool _isSearching;

    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>
    /// Available link types for selection.
    /// </summary>
    public IEnumerable<LinkType> LinkTypes => Enum.GetValues<LinkType>();

    /// <summary>
    /// The selected document ID if confirmed.
    /// </summary>
    public Guid? ResultDocumentId { get; private set; }

    /// <summary>
    /// The selected link type if confirmed.
    /// </summary>
    public LinkType? ResultLinkType { get; private set; }

    /// <summary>
    /// Whether the dialog was confirmed.
    /// </summary>
    public bool DialogResult { get; private set; }

    /// <summary>
    /// Action to close the dialog (set by view).
    /// </summary>
    public Action? CloseDialog { get; set; }

    public LinkDocumentDialogViewModel(Guid sourceDocumentId)
    {
        _sourceDocumentId = sourceDocumentId;
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            SearchResults.Clear();
            return;
        }

        IsSearching = true;
        ErrorMessage = null;

        try
        {
            var documentService = ServiceLocator.GetService<IDocumentService>();
            var results = await documentService.SearchAsync(SearchQuery, null, null);

            SearchResults.Clear();
            foreach (var doc in results.Where(d => d.Id != _sourceDocumentId))
            {
                SearchResults.Add(doc);
            }

            if (SearchResults.Count == 0)
            {
                ErrorMessage = "No documents found matching your search.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Search failed: {ex.Message}";
        }
        finally
        {
            IsSearching = false;
        }
    }

    [RelayCommand]
    private void Confirm()
    {
        if (SelectedDocument == null)
        {
            ErrorMessage = "Please select a document to link.";
            return;
        }

        ResultDocumentId = SelectedDocument.Id;
        ResultLinkType = SelectedLinkType;
        DialogResult = true;
        CloseDialog?.Invoke();
    }

    public void Cancel()
    {
        DialogResult = false;
        CloseDialog?.Invoke();
    }
}
