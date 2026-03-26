using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the Archive view, managing archived documents browsing and operations.
/// </summary>
public partial class ArchiveViewModel : ViewModelBase
{
    private readonly IArchiveService _archiveService;
    private readonly ICategoryService _categoryService;

    public ArchiveViewModel()
    {
        _archiveService = ServiceLocator.GetService<IArchiveService>();
        _categoryService = ServiceLocator.GetService<ICategoryService>();

        LoadArchivedDocumentsCommand = new AsyncRelayCommand(LoadArchivedDocumentsAsync);
        SearchCommand = new AsyncRelayCommand(SearchAsync);
        UnarchiveCommand = new AsyncRelayCommand(UnarchiveSelectedAsync, CanUnarchive);
        ViewDocumentCommand = new RelayCommand(ViewDocument, CanViewDocument);

        // Load on construction
        _ = LoadArchivedDocumentsAsync();
        _ = LoadCategoriesAsync();
        _ = LoadStatisticsAsync();
    }

    // Observable properties
    [ObservableProperty]
    private ObservableCollection<ArchivedDocumentDto> _archivedDocuments = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UnarchiveCommand))]
    [NotifyCanExecuteChangedFor(nameof(ViewDocumentCommand))]
    private ArchivedDocumentDto? _selectedDocument;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isSearching;

    [ObservableProperty]
    private ArchiveStatisticsDto? _archiveStatistics;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSearchResults))]
    private int? _searchResultCount;

    public bool HasSearchResults => SearchResultCount.HasValue;

    // Computed statistics properties for UI binding
    public int TotalArchived => ArchiveStatistics?.TotalArchived ?? 0;
    public int ArchivedThisMonth => ArchiveStatistics?.ArchivedThisMonth ?? 0;
    public int ArchivedThisYear => ArchiveStatistics?.ArchivedThisYear ?? 0;
    public int NearingExpiry => ArchiveStatistics?.NearingRetentionExpiry ?? 0;

    // Commands
    public IAsyncRelayCommand LoadArchivedDocumentsCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IAsyncRelayCommand UnarchiveCommand { get; }
    public IRelayCommand ViewDocumentCommand { get; }

    // Methods
    private async Task LoadArchivedDocumentsAsync()
    {
        IsLoading = true;
        SearchResultCount = null;
        try
        {
            var docs = await _archiveService.GetArchivedDocumentsAsync();
            ArchivedDocuments = new ObservableCollection<ArchivedDocumentDto>(docs);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load archived documents: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var cats = await _categoryService.GetActiveAsync();
            Categories = new ObservableCollection<Category>(cats);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load categories: {ex.Message}");
        }
    }

    private async Task LoadStatisticsAsync()
    {
        try
        {
            ArchiveStatistics = await _archiveService.GetArchiveStatisticsAsync();
            OnPropertyChanged(nameof(TotalArchived));
            OnPropertyChanged(nameof(ArchivedThisMonth));
            OnPropertyChanged(nameof(ArchivedThisYear));
            OnPropertyChanged(nameof(NearingExpiry));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load archive statistics: {ex.Message}");
        }
    }

    private async Task SearchAsync()
    {
        IsLoading = true;
        IsSearching = true;
        try
        {
            var docs = await _archiveService.GetArchivedDocumentsAsync(
                string.IsNullOrWhiteSpace(SearchQuery) ? null : SearchQuery,
                SelectedCategory?.Id);
            ArchivedDocuments = new ObservableCollection<ArchivedDocumentDto>(docs);

            if (!string.IsNullOrWhiteSpace(SearchQuery) || SelectedCategory != null)
            {
                SearchResultCount = ArchivedDocuments.Count;
            }
            else
            {
                SearchResultCount = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to search archived documents: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
            IsSearching = false;
        }
    }

    private bool CanUnarchive() => SelectedDocument != null;

    private async Task UnarchiveSelectedAsync()
    {
        if (SelectedDocument == null) return;

        IsLoading = true;
        try
        {
            await _archiveService.UnarchiveAsync(SelectedDocument.Id);

            // Refresh the list and statistics
            await LoadArchivedDocumentsAsync();
            await LoadStatisticsAsync();
            SelectedDocument = null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to unarchive document: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanViewDocument() => SelectedDocument != null;

    private void ViewDocument()
    {
        if (SelectedDocument == null) return;

        // Navigate to document viewer via MainWindowViewModel
        var mainVm = ServiceLocator.GetService<MainWindowViewModel>();
        var viewerVm = new DocumentViewerViewModel();
        viewerVm.CloseAction = () => mainVm.CurrentView = this;
        mainVm.CurrentView = viewerVm;

        // Start loading document
        _ = viewerVm.LoadDocumentCommand.ExecuteAsync(SelectedDocument.Id);
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        // Trigger search when category changes
        _ = SearchAsync();
    }
}
