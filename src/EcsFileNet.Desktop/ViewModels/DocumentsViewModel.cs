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

/// <summary>
/// Represents a related document item for display in the UI.
/// </summary>
/// <param name="DocumentId">The document's unique identifier.</param>
/// <param name="ReferenceNumber">The document's reference number.</param>
/// <param name="Subject">The document's subject.</param>
/// <param name="LinkType">The type of link relationship.</param>
/// <param name="LinkId">The link's ID (null for suggestions).</param>
/// <param name="IsManual">Whether this was a manually created link.</param>
/// <param name="Score">Similarity score for suggestions.</param>
public record RelatedDocumentItem(
    Guid DocumentId,
    string ReferenceNumber,
    string Subject,
    LinkType LinkType,
    Guid? LinkId,
    bool IsManual,
    double? Score = null
);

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

        // Load on construction
        _ = LoadDocumentsAsync();
        _ = LoadCategoriesAsync();
    }

    // Action to show new document dialog (set by view)
    public Func<Task<Document?>>? ShowNewDocumentDialog { get; set; }

    // Observable properties
    [ObservableProperty]
    private ObservableCollection<Document> _documents = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanArchiveDocument))]
    private Document? _selectedDocument;

    /// <summary>
    /// True if the selected document can be archived (must be in Completed stage).
    /// </summary>
    public bool CanArchiveDocument => SelectedDocument?.WorkflowStage == WorkflowStage.Completed;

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

    // Related documents properties
    [ObservableProperty]
    private ObservableCollection<RelatedDocumentItem> _relatedDocuments = new();

    [ObservableProperty]
    private ObservableCollection<RelatedDocumentItem> _suggestedDocuments = new();

    [ObservableProperty]
    private ObservableCollection<DocumentKeyword> _documentKeywords = new();

    [ObservableProperty]
    private bool _isLoadingRelated;

    // Workflow panel (Phase 9)
    [ObservableProperty]
    private WorkflowPanelViewModel? _workflowPanel;

    // Signature panel (Phase 13)
    [ObservableProperty]
    private SignaturePanelViewModel? _signaturePanel;

    // File import (Phase 10)
    [ObservableProperty]
    private bool _isImporting;

    // Barcode search (Phase 11)
    [ObservableProperty]
    private string? _barcodeSearchQuery;

    /// <summary>
    /// Action to open file picker for importing files (set by view).
    /// </summary>
    public Func<Task<IReadOnlyList<string>?>>? OpenFilePickerForImport { get; set; }

    // Extended metadata computed properties (Phase 8)
    /// <summary>
    /// True if the document is overdue (expected completion date has passed and not completed).
    /// </summary>
    public bool IsOverdue => SelectedDocument?.ExpectedCompletionDate.HasValue == true
        && SelectedDocument.ExpectedCompletionDate.Value < DateTime.Today
        && !SelectedDocument.ActualCompletionDate.HasValue;

    /// <summary>
    /// True if the document has an upcoming follow-up within 7 days.
    /// </summary>
    public bool HasFollowUp => SelectedDocument?.FollowUpDate.HasValue == true
        && SelectedDocument.FollowUpDate.Value <= DateTime.Today.AddDays(7)
        && SelectedDocument.FollowUpDate.Value >= DateTime.Today;

    // Commands
    public IAsyncRelayCommand LoadDocumentsCommand { get; }
    public IAsyncRelayCommand SearchCommand { get; }
    public IRelayCommand NewDocumentCommand { get; }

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

    private void NewDocument()
    {
        _ = NewDocumentAsync();
    }

    private async Task NewDocumentAsync()
    {
        if (ShowNewDocumentDialog == null) return;

        var createdDoc = await ShowNewDocumentDialog();
        if (createdDoc != null)
        {
            // Refresh the list to show the new document
            await LoadDocumentsAsync();
            SelectedDocument = createdDoc;
        }
    }

    // When selected document changes, load related documents and workflow panel
    partial void OnSelectedDocumentChanged(Document? value)
    {
        // Detail panel will bind to SelectedDocument
        // Notify extended metadata computed properties
        OnPropertyChanged(nameof(IsOverdue));
        OnPropertyChanged(nameof(HasFollowUp));

        // Notify that OpenDocumentViewer command availability may have changed
        OpenDocumentViewerCommand.NotifyCanExecuteChanged();

        // Load related documents asynchronously
        _ = LoadRelatedDocumentsAsync();

        // Load workflow panel asynchronously
        _ = LoadWorkflowPanelAsync();

        // Load signature panel asynchronously (Phase 13)
        _ = LoadSignaturePanelAsync();
    }

    private async Task LoadRelatedDocumentsAsync()
    {
        if (SelectedDocument == null)
        {
            RelatedDocuments.Clear();
            SuggestedDocuments.Clear();
            DocumentKeywords.Clear();
            return;
        }

        IsLoadingRelated = true;
        try
        {
            var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();

            // Load existing links
            var links = await linkingService.GetLinksForDocumentAsync(SelectedDocument.Id);
            RelatedDocuments.Clear();
            foreach (var link in links)
            {
                var otherDoc = link.SourceDocumentId == SelectedDocument.Id
                    ? link.TargetDocument
                    : link.SourceDocument;
                RelatedDocuments.Add(new RelatedDocumentItem(
                    otherDoc.Id,
                    otherDoc.ReferenceNumber,
                    otherDoc.Subject,
                    link.LinkType,
                    link.Id,
                    !link.IsAutoSuggested
                ));
            }

            // Load suggestions
            var suggestions = await linkingService.GetSuggestionsAsync(SelectedDocument.Id);
            SuggestedDocuments.Clear();
            foreach (var s in suggestions)
            {
                SuggestedDocuments.Add(new RelatedDocumentItem(
                    s.DocumentId,
                    s.ReferenceNumber,
                    s.Subject,
                    LinkType.Related,
                    null,
                    false,
                    s.Score
                ));
            }

            // Load keywords
            var keywords = await linkingService.GetKeywordsAsync(SelectedDocument.Id);
            DocumentKeywords.Clear();
            foreach (var k in keywords)
                DocumentKeywords.Add(k);
        }
        finally
        {
            IsLoadingRelated = false;
        }
    }

    [RelayCommand]
    private async Task AcceptSuggestion(RelatedDocumentItem item)
    {
        if (SelectedDocument == null) return;
        var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
        await linkingService.CreateLinkAsync(SelectedDocument.Id, item.DocumentId, LinkType.Related);
        await LoadRelatedDocumentsAsync();
    }

    [RelayCommand]
    private async Task RemoveLink(RelatedDocumentItem item)
    {
        if (item.LinkId == null) return;
        var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
        await linkingService.DeleteLinkAsync(item.LinkId.Value);
        await LoadRelatedDocumentsAsync();
    }

    // Action to show link document dialog (set by view)
    public Func<Guid, Task<(Guid?, LinkType?)>>? ShowLinkDocumentDialog { get; set; }

    [RelayCommand]
    private async Task AddManualLink()
    {
        if (SelectedDocument == null || ShowLinkDocumentDialog == null) return;

        var result = await ShowLinkDocumentDialog(SelectedDocument.Id);

        if (result.Item1.HasValue)
        {
            var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
            await linkingService.CreateLinkAsync(
                SelectedDocument.Id,
                result.Item1.Value,
                result.Item2 ?? LinkType.Related
            );
            await LoadRelatedDocumentsAsync();
        }
    }

    // Workflow panel methods (Phase 9)

    private async Task LoadWorkflowPanelAsync()
    {
        if (SelectedDocument == null)
        {
            WorkflowPanel = null;
            return;
        }

        var workflowService = ServiceLocator.GetService<IWorkflowService>();
        if (workflowService == null) return;

        WorkflowPanel = new WorkflowPanelViewModel(workflowService);
        WorkflowPanel.OnTransitionCompleted += async () => await RefreshSelectedDocumentAsync();
        WorkflowPanel.OnAssignmentCompleted += async () => await RefreshSelectedDocumentAsync();

        // Get assignee from active assignment if any
        var assignee = SelectedDocument.WorkflowAssignments?.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName;

        await WorkflowPanel.LoadAsync(
            SelectedDocument.Id,
            SelectedDocument.WorkflowStage.ToString(),
            assignee);
    }

    private async Task RefreshSelectedDocumentAsync()
    {
        if (SelectedDocument == null) return;

        // Reload document to get updated workflow state
        var updated = await _documentService.GetByIdAsync(SelectedDocument.Id);
        if (updated != null)
        {
            var index = Documents.IndexOf(SelectedDocument);
            if (index >= 0)
            {
                Documents[index] = updated;
                SelectedDocument = updated;
            }
        }
    }

    // Signature panel methods (Phase 13)

    private async Task LoadSignaturePanelAsync()
    {
        if (SelectedDocument == null)
        {
            SignaturePanel = null;
            return;
        }

        var signatureService = ServiceLocator.GetService<ISignatureService>();
        var authService = ServiceLocator.GetService<IAuthenticationService>();
        if (signatureService == null || authService == null) return;

        SignaturePanel = new SignaturePanelViewModel(signatureService, authService);
        SignaturePanel.SignatureRequested += OnSignatureRequested;
        SignaturePanel.RejectRequested += OnRejectRequested;
        SignaturePanel.AddSignatureRequested += OnAddSignatureRequested;

        await SignaturePanel.LoadSignaturesAsync(SelectedDocument.Id);
    }

    private async void OnSignatureRequested(object? sender, EcsFileNet.Shared.DTOs.DocumentSignatureDto signature)
    {
        if (OwnerWindow == null) return;

        var authService = ServiceLocator.GetService<IAuthenticationService>();
        var currentUserDisplayName = authService?.GetDisplayName() ?? "";

        var dialog = new SignDocumentDialog(signature, currentUserDisplayName);
        var result = await dialog.ShowDialog<bool>(OwnerWindow);

        if (result && dialog.Result != null)
        {
            try
            {
                var signatureService = ServiceLocator.GetService<ISignatureService>();
                if (signatureService != null)
                {
                    await signatureService.CaptureSignatureAsync(signature.Id, dialog.Result);
                    await SignaturePanel!.RefreshAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture signature: {ex.Message}");
            }
        }
    }

    private async void OnRejectRequested(object? sender, EcsFileNet.Shared.DTOs.DocumentSignatureDto signature)
    {
        if (OwnerWindow == null) return;

        var dialog = new RejectSignatureDialog(signature);
        var result = await dialog.ShowDialog<bool>(OwnerWindow);

        if (result && !string.IsNullOrWhiteSpace(dialog.RejectionReason))
        {
            try
            {
                var signatureService = ServiceLocator.GetService<ISignatureService>();
                if (signatureService != null)
                {
                    await signatureService.RejectSignatureAsync(
                        signature.Id,
                        new EcsFileNet.Shared.DTOs.RejectSignatureRequest(dialog.RejectionReason));
                    await SignaturePanel!.RefreshAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to reject signature: {ex.Message}");
            }
        }
    }

    private void OnAddSignatureRequested(object? sender, EventArgs e)
    {
        // TODO: Implement add signature requirement dialog
        // This is a placeholder for future enhancement - allows admin users
        // to add new signature requirements to a document
        Console.WriteLine("Add signature requirement requested - feature pending");
    }

    // File import and scanner methods (Phase 10)

    /// <summary>
    /// Owner window for showing dialogs (set by view).
    /// </summary>
    public Window? OwnerWindow { get; set; }

    /// <summary>
    /// Opens the scan document dialog and creates documents from scanned pages.
    /// </summary>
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

    /// <summary>
    /// Creates documents from scanned pages.
    /// </summary>
    /// <param name="scanResult">The scan result containing scanned pages.</param>
    private async Task CreateDocumentsFromScanAsync(ScanResult scanResult)
    {
        if (scanResult.Pages.Count == 0) return;

        IsImporting = true;
        try
        {
            // Get default category
            var defaultCategory = Categories.FirstOrDefault();
            if (defaultCategory == null)
            {
                await LoadCategoriesAsync();
                defaultCategory = Categories.FirstOrDefault();
            }

            if (defaultCategory == null)
            {
                Console.WriteLine("Cannot create document: No categories available");
                return;
            }

            if (scanResult.Pages.Count == 1)
            {
                // Single page = single document
                var page = scanResult.Pages[0];
                var request = new CreateDocumentRequest(
                    Subject: $"Scanned Document {DateTime.Now:yyyy-MM-dd HH:mm}",
                    CategoryId: defaultCategory.Id,
                    Sender: null,
                    ReceivedDate: DateTime.Today,
                    IsOutgoing: false,
                    ParentDocumentId: null,
                    InitialFileContent: page.ImageStream,
                    InitialFileName: page.SuggestedFileName
                );
                await _documentService.CreateAsync(request);
            }
            else
            {
                // Multiple pages = document with first page as version, rest as attachments
                var firstPage = scanResult.Pages[0];
                var request = new CreateDocumentRequest(
                    Subject: $"Scanned Document ({scanResult.Pages.Count} pages) {DateTime.Now:yyyy-MM-dd HH:mm}",
                    CategoryId: defaultCategory.Id,
                    Sender: null,
                    ReceivedDate: DateTime.Today,
                    IsOutgoing: false,
                    ParentDocumentId: null,
                    InitialFileContent: firstPage.ImageStream,
                    InitialFileName: firstPage.SuggestedFileName
                );
                var document = await _documentService.CreateAsync(request);

                // Add remaining pages as attachments
                for (int i = 1; i < scanResult.Pages.Count; i++)
                {
                    var page = scanResult.Pages[i];
                    await _documentService.AddAttachmentAsync(
                        document.Id,
                        page.ImageStream,
                        page.SuggestedFileName,
                        $"Page {i + 1} of {scanResult.Pages.Count}");
                }
            }

            // Refresh document list
            await LoadDocumentsAsync();
        }
        finally
        {
            IsImporting = false;
        }
    }

    // Barcode methods (Phase 11)

    /// <summary>
    /// Searches for a document by barcode (instant lookup).
    /// </summary>
    [RelayCommand]
    private async Task SearchByBarcodeAsync()
    {
        if (string.IsNullOrWhiteSpace(BarcodeSearchQuery))
            return;

        IsLoading = true;
        try
        {
            var document = await _searchService.FindByBarcodeAsync(BarcodeSearchQuery);

            if (document != null)
            {
                // Clear list and show found document
                Documents.Clear();
                Documents.Add(document);
                SelectedDocument = document;
                BarcodeSearchQuery = string.Empty;
                SearchResultCount = 1;
            }
            else
            {
                // Show no results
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

    /// <summary>
    /// Opens the print barcode label dialog for the selected document.
    /// </summary>
    [RelayCommand]
    private async Task PrintBarcodeLabelAsync()
    {
        if (SelectedDocument == null || string.IsNullOrEmpty(SelectedDocument.Barcode) || OwnerWindow == null)
            return;

        var dialog = new PrintBarcodeLabelDialog();
        dialog.DataContext = new PrintBarcodeLabelViewModel(
            SelectedDocument.Id,
            SelectedDocument.Barcode,
            SelectedDocument.Subject);

        await dialog.ShowDialog(OwnerWindow);
    }

    /// <summary>
    /// Opens file picker and imports selected files as new documents.
    /// </summary>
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

    // Document Viewer methods (Phase 12)

    /// <summary>
    /// Opens the document viewer for the selected document.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanOpenDocumentViewer))]
    private void OpenDocumentViewer()
    {
        if (SelectedDocument == null) return;

        // Navigate to viewer via MainWindowViewModel
        var mainVm = ServiceLocator.GetService<MainWindowViewModel>();
        var viewerVm = new DocumentViewerViewModel();
        viewerVm.CloseAction = () => mainVm.CurrentView = this;
        mainVm.CurrentView = viewerVm;

        // Start loading document
        _ = viewerVm.LoadDocumentCommand.ExecuteAsync(SelectedDocument.Id);
    }

    private bool CanOpenDocumentViewer()
    {
        if (SelectedDocument == null) return false;

        // Check if document has a version with renderable MIME type
        var latestVersion = SelectedDocument.Versions
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();

        if (latestVersion == null || string.IsNullOrEmpty(latestVersion.MimeType))
            return false;

        var renderService = ServiceLocator.GetService<IDocumentRenderService>();
        return renderService?.CanRender(latestVersion.MimeType) == true;
    }

    /// <summary>
    /// Imports multiple files as new documents.
    /// Called by drag-drop handler or file picker.
    /// </summary>
    /// <param name="filePaths">List of file paths to import.</param>
    public async Task ImportFilesAsync(IReadOnlyList<string> filePaths)
    {
        if (IsImporting || filePaths.Count == 0) return;

        IsImporting = true;
        try
        {
            // Get default category (first available)
            var defaultCategory = Categories.FirstOrDefault();
            if (defaultCategory == null)
            {
                // Try to load categories if not loaded yet
                await LoadCategoriesAsync();
                defaultCategory = Categories.FirstOrDefault();
            }

            if (defaultCategory == null)
            {
                Console.WriteLine("Cannot import files: No categories available");
                return;
            }

            foreach (var filePath in filePaths)
            {
                try
                {
                    var fileName = Path.GetFileName(filePath);
                    await using var stream = File.OpenRead(filePath);

                    // Create a new document with the file as initial version
                    var request = new CreateDocumentRequest(
                        Subject: Path.GetFileNameWithoutExtension(filePath),
                        CategoryId: defaultCategory.Id,
                        Sender: null,
                        ReceivedDate: DateTime.Today,
                        IsOutgoing: false, // Default to incoming
                        ParentDocumentId: null,
                        InitialFileContent: stream,
                        InitialFileName: fileName
                    );

                    await _documentService.CreateAsync(request);
                }
                catch (Exception ex)
                {
                    // Log error but continue with other files
                    Console.WriteLine($"Failed to import {filePath}: {ex.Message}");
                }
            }

            // Refresh document list
            await LoadDocumentsAsync();
        }
        finally
        {
            IsImporting = false;
        }
    }

    // Archive methods (Phase 16)

    /// <summary>
    /// Archives the selected document after showing the archive dialog.
    /// Only available when document is in Completed stage.
    /// </summary>
    [RelayCommand]
    private async Task ArchiveDocumentAsync()
    {
        if (SelectedDocument == null || OwnerWindow == null) return;

        // Verify document is in Completed stage
        if (SelectedDocument.WorkflowStage != WorkflowStage.Completed)
        {
            Console.WriteLine("Cannot archive document: Document must be in Completed stage");
            return;
        }

        // Show archive dialog
        var dialog = new ArchiveDocumentDialog(
            SelectedDocument.Subject,
            SelectedDocument.ReferenceNumber);

        var result = await dialog.ShowDialog<bool>(OwnerWindow);

        if (result && dialog.Result != null)
        {
            try
            {
                var archiveService = ServiceLocator.GetService<IArchiveService>();
                await archiveService.ArchiveAsync(
                    SelectedDocument.Id,
                    dialog.Result.Reason,
                    dialog.Result.RetentionPolicyMonths);

                // Refresh the document list
                await LoadDocumentsAsync();
                SelectedDocument = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to archive document: {ex.Message}");
            }
        }
    }
}
