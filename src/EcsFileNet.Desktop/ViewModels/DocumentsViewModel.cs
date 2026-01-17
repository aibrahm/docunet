using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class DocumentsViewModel : ViewModelBase
{
    private readonly IDocumentService _documentService;
    private readonly ICategoryService _categoryService;
    private readonly ISearchService _searchService;

    public DocumentsViewModel()
    {
        _documentService = ServiceLocator.GetService<IDocumentService>();
        _categoryService = ServiceLocator.GetService<ICategoryService>();
        _searchService = ServiceLocator.GetService<ISearchService>();

        LoadDocumentsCommand = new AsyncRelayCommand(LoadDocumentsAsync);
        SearchCommand = new AsyncRelayCommand(SearchAsync);

        // Load on construction
        _ = LoadDocumentsAsync();
        _ = LoadCategoriesAsync();
    }

    // Observable properties
    [ObservableProperty]
    private ObservableCollection<Document> _documents = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Document? _selectedDocument;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isSearching;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSearchResults))]
    private int? _searchResultCount;

    public bool HasSearchResults => SearchResultCount.HasValue;

    // Commands
    public IAsyncRelayCommand LoadDocumentsCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }

    // Methods
    private async Task LoadDocumentsAsync()
    {
        IsLoading = true;
        SearchResultCount = null; // Clear search result count when loading all
        try
        {
            var docs = await _documentService.GetAllAsync();
            Documents = new ObservableCollection<Document>(docs);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var cats = await _categoryService.GetActiveAsync();
        Categories = new ObservableCollection<Category>(cats);
    }

    private async Task SearchAsync()
    {
        IsLoading = true;
        IsSearching = true;
        try
        {
            var docs = await _documentService.SearchAsync(
                string.IsNullOrWhiteSpace(SearchQuery) ? null : SearchQuery,
                SelectedCategory?.Id,
                null);
            Documents = new ObservableCollection<Document>(docs);

            // Update search result count when performing a search
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                SearchResultCount = docs.Count;
            }
            else
            {
                SearchResultCount = null;
            }
        }
        finally
        {
            IsLoading = false;
            IsSearching = false;
        }
    }

    // When selected document changes, could load full details
    partial void OnSelectedDocumentChanged(Document? value)
    {
        // Detail panel will bind to SelectedDocument
    }
}
