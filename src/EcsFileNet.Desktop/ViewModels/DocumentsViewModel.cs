using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Shared.Models;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Desktop.Views;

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
        NewDocumentCommand = new RelayCommand(NewDocument);

        _ = LoadDocumentsAsync();
        _ = LoadCategoriesAsync();
    }

    // Action to show new document dialog (set by view)
    public Func<Task<Document?>>? ShowNewDocumentDialog { get; set; }

    // Action to open file picker for importing files (set by view)
    public Func<Task<IReadOnlyList<string>?>>? OpenFilePickerForImport { get; set; }

    // Owner window for dialogs (set by view)
    public Window? OwnerWindow { get; set; }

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

    [ObservableProperty]
    private bool _isImporting;

    [ObservableProperty]
    private string? _barcodeSearchQuery;

    // Commands
    public IAsyncRelayCommand LoadDocumentsCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IRelayCommand NewDocumentCommand { get; }

    // --- Navigation ---

    [RelayCommand]
    private void OpenDocumentDetail()
    {
        if (SelectedDocument == null) return;

        var mainVm = ServiceLocator.GetService<MainWindowViewModel>();
        var detailVm = new DocumentDetailViewModel(SelectedDocument.Id);
        detailVm.CloseAction = () => mainVm.CurrentView = this;
        mainVm.CurrentView = detailVm;
    }

    // --- List operations ---

    private async Task LoadDocumentsAsync()
    {
        IsLoading = true;
        SearchResultCount = null;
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
            SearchResultCount = !string.IsNullOrWhiteSpace(SearchQuery) ? docs.Count : null;
        }
        finally
        {
            IsLoading = false;
            IsSearching = false;
        }
    }

    private void NewDocument() => _ = NewDocumentAsync();

    private async Task NewDocumentAsync()
    {
        if (ShowNewDocumentDialog == null) return;

        var createdDoc = await ShowNewDocumentDialog();
        if (createdDoc != null)
        {
            await LoadDocumentsAsync();
            // Navigate straight to the new document's detail page
            SelectedDocument = Documents.FirstOrDefault(d => d.Id == createdDoc.Id);
            if (SelectedDocument != null)
                OpenDocumentDetail();
        }
    }

    // --- Barcode search ---

    [RelayCommand]
    private async Task SearchByBarcodeAsync()
    {
        if (string.IsNullOrWhiteSpace(BarcodeSearchQuery)) return;

        IsLoading = true;
        try
        {
            var document = await _searchService.FindByBarcodeAsync(BarcodeSearchQuery);
            if (document != null)
            {
                Documents.Clear();
                Documents.Add(document);
                SelectedDocument = document;
                BarcodeSearchQuery = string.Empty;
                SearchResultCount = 1;
            }
            else
            {
                Documents.Clear();
                SelectedDocument = null;
                SearchResultCount = 0;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    // --- Scan ---

    [RelayCommand]
    private async Task ScanDocumentAsync()
    {
        if (OwnerWindow == null) return;

        var dialog = new ScanDocumentDialog();
        await dialog.ShowDialog(OwnerWindow);

        var result = dialog.Result;
        if (result?.Success == true && result.Pages.Count > 0)
        {
            await CreateDocumentsFromScanAsync(result);
        }
    }

    private async Task CreateDocumentsFromScanAsync(ScanResult scanResult)
    {
        if (scanResult.Pages.Count == 0) return;

        IsImporting = true;
        try
        {
            var defaultCategory = Categories.FirstOrDefault();
            if (defaultCategory == null)
            {
                await LoadCategoriesAsync();
                defaultCategory = Categories.FirstOrDefault();
            }
            if (defaultCategory == null) return;

            if (scanResult.Pages.Count == 1)
            {
                var page = scanResult.Pages[0];
                var request = new CreateDocumentRequest(
                    Subject: $"Scanned Document {DateTime.Now:yyyy-MM-dd HH:mm}",
                    CategoryId: defaultCategory.Id,
                    Sender: null,
                    ReceivedDate: DateTime.Today,
                    IsOutgoing: false,
                    InitialFileContent: page.ImageStream,
                    InitialFileName: page.SuggestedFileName
                );
                await _documentService.CreateAsync(request);
            }
            else
            {
                var firstPage = scanResult.Pages[0];
                var request = new CreateDocumentRequest(
                    Subject: $"Scanned Document ({scanResult.Pages.Count} pages) {DateTime.Now:yyyy-MM-dd HH:mm}",
                    CategoryId: defaultCategory.Id,
                    Sender: null,
                    ReceivedDate: DateTime.Today,
                    IsOutgoing: false,
                    InitialFileContent: firstPage.ImageStream,
                    InitialFileName: firstPage.SuggestedFileName
                );
                var document = await _documentService.CreateAsync(request);

                for (int i = 1; i < scanResult.Pages.Count; i++)
                {
                    var page = scanResult.Pages[i];
                    await _documentService.AddAttachmentAsync(
                        document.Id, page.ImageStream, page.SuggestedFileName,
                        $"Page {i + 1} of {scanResult.Pages.Count}");
                }
            }

            await LoadDocumentsAsync();
        }
        finally
        {
            IsImporting = false;
        }
    }

    // --- File import ---

    [RelayCommand]
    private async Task ImportFilesFromPickerAsync()
    {
        if (OpenFilePickerForImport == null) return;

        var filePaths = await OpenFilePickerForImport();
        if (filePaths != null && filePaths.Count > 0)
        {
            await ImportFilesAsync(filePaths);
        }
    }

    public async Task ImportFilesAsync(IReadOnlyList<string> filePaths)
    {
        if (IsImporting || filePaths.Count == 0) return;

        IsImporting = true;
        try
        {
            var defaultCategory = Categories.FirstOrDefault();
            if (defaultCategory == null)
            {
                await LoadCategoriesAsync();
                defaultCategory = Categories.FirstOrDefault();
            }
            if (defaultCategory == null) return;

            foreach (var filePath in filePaths)
            {
                try
                {
                    var fileName = Path.GetFileName(filePath);
                    await using var stream = File.OpenRead(filePath);

                    var request = new CreateDocumentRequest(
                        Subject: Path.GetFileNameWithoutExtension(filePath),
                        CategoryId: defaultCategory.Id,
                        Sender: null,
                        ReceivedDate: DateTime.Today,
                        IsOutgoing: false,
                        InitialFileContent: stream,
                        InitialFileName: fileName
                    );

                    await _documentService.CreateAsync(request);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to import {filePath}: {ex.Message}");
                }
            }

            await LoadDocumentsAsync();
        }
        finally
        {
            IsImporting = false;
        }
    }
}
