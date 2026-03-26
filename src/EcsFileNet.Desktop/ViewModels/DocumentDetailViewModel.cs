using System;
using System.Collections.ObjectModel;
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

/// <summary>
/// ViewModel for the document detail view, providing full document information,
/// section navigation, workflow, signatures, and related documents.
/// </summary>
public partial class DocumentDetailViewModel : ViewModelBase
{
    private readonly IDocumentService _documentService;
    private readonly IDocumentLinkingService _documentLinkingService;

    // Named delegates for event handler cleanup (prevents memory leaks)
    private readonly Action _onWorkflowTransition;
    private readonly Action _onWorkflowAssignment;

    // --- Navigation ---

    /// <summary>
    /// The document ID this detail view is displaying.
    /// </summary>
    public Guid DocumentId { get; }

    /// <summary>
    /// Action to close the detail view and navigate back (set by caller).
    /// </summary>
    public Action? CloseAction { get; set; }

    /// <summary>
    /// Owner window for showing dialogs (set by view).
    /// </summary>
    public Window? OwnerWindow { get; set; }

    // --- Document ---

    [ObservableProperty]
    private Document? _document;

    [ObservableProperty]
    private bool _isLoading;

    // --- Section navigation ---

    [ObservableProperty]
    private string _selectedSection = "Details";

    public bool IsDetailsSelected => SelectedSection == "Details";
    public bool IsFilesSelected => SelectedSection == "Files";
    public bool IsWorkflowSelected => SelectedSection == "Workflow";
    public bool IsRelatedSelected => SelectedSection == "Related";
    public bool IsOcrSelected => SelectedSection == "OCR";

    // --- Workflow ---

    [ObservableProperty]
    private WorkflowPanelViewModel? _workflowPanel;

    // --- Signatures ---

    [ObservableProperty]
    private SignaturePanelViewModel? _signaturePanel;

    // --- Related documents ---

    [ObservableProperty]
    private ObservableCollection<RelatedDocumentItem> _relatedDocuments = new();

    [ObservableProperty]
    private ObservableCollection<RelatedDocumentItem> _suggestedDocuments = new();

    [ObservableProperty]
    private ObservableCollection<DocumentKeyword> _documentKeywords = new();

    [ObservableProperty]
    private bool _isLoadingRelated;

    // --- Computed from Document ---

    /// <summary>
    /// True if the document is overdue (expected completion date has passed and not completed).
    /// </summary>
    public bool IsOverdue => Document?.ExpectedCompletionDate.HasValue == true
        && Document.ExpectedCompletionDate.Value < DateTime.Today
        && !Document.ActualCompletionDate.HasValue;

    /// <summary>
    /// True if the document has an upcoming follow-up within 7 days.
    /// </summary>
    public bool HasFollowUp => Document?.FollowUpDate.HasValue == true
        && Document.FollowUpDate.Value <= DateTime.Today.AddDays(7)
        && Document.FollowUpDate.Value >= DateTime.Today;

    /// <summary>
    /// True if the document can be archived (must be in Completed stage).
    /// </summary>
    public bool CanArchiveDocument => Document?.WorkflowStage == WorkflowStage.Completed;

    // --- Dialog delegates (set by code-behind) ---

    /// <summary>
    /// Action to show link document dialog. Returns (targetDocumentId, linkType) or (null, null) if cancelled.
    /// </summary>
    public Func<Guid, Task<(Guid?, LinkType?)>>? ShowLinkDocumentDialog { get; set; }

    // --- Constructor ---

    public DocumentDetailViewModel(Guid documentId)
    {
        DocumentId = documentId;

        _documentService = ServiceLocator.GetService<IDocumentService>();
        _documentLinkingService = ServiceLocator.GetService<IDocumentLinkingService>();

        // Named delegates for safe event subscription/unsubscription
        _onWorkflowTransition = async () =>
        {
            try { await RefreshDocumentAsync(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Workflow transition refresh failed: {ex.Message}"); }
        };
        _onWorkflowAssignment = async () =>
        {
            try { await RefreshDocumentAsync(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Workflow assignment refresh failed: {ex.Message}"); }
        };

        _ = LoadAsync();
    }

    // --- Section navigation partial method ---

    partial void OnSelectedSectionChanged(string value)
    {
        OnPropertyChanged(nameof(IsDetailsSelected));
        OnPropertyChanged(nameof(IsFilesSelected));
        OnPropertyChanged(nameof(IsWorkflowSelected));
        OnPropertyChanged(nameof(IsRelatedSelected));
        OnPropertyChanged(nameof(IsOcrSelected));
    }

    // --- Commands ---

    /// <summary>
    /// Selects the specified section tab.
    /// </summary>
    [RelayCommand]
    private void SelectSection(string section)
    {
        SelectedSection = section;
    }

    /// <summary>
    /// Navigates back by invoking the CloseAction.
    /// </summary>
    [RelayCommand]
    private void GoBack()
    {
        CloseAction?.Invoke();
    }

    /// <summary>
    /// Opens the document viewer for this document.
    /// </summary>
    [RelayCommand]
    private void OpenDocumentViewer()
    {
        if (Document == null) return;

        // Capture document ID before switching views (view switch may affect state)
        var documentId = Document.Id;

        // Navigate to viewer via MainWindowViewModel
        var mainVm = ServiceLocator.GetService<MainWindowViewModel>();
        var viewerVm = new DocumentViewerViewModel();
        viewerVm.CloseAction = () => mainVm.CurrentView = this;
        mainVm.CurrentView = viewerVm;

        // Start loading document
        _ = viewerVm.LoadDocumentCommand.ExecuteAsync(documentId);
    }

    /// <summary>
    /// Archives the document after showing the archive dialog.
    /// Only available when document is in Completed stage.
    /// </summary>
    [RelayCommand]
    private async Task ArchiveDocumentAsync()
    {
        if (Document == null || OwnerWindow == null) return;

        // Verify document is in Completed stage
        if (Document.WorkflowStage != WorkflowStage.Completed)
        {
            System.Diagnostics.Debug.WriteLine("Cannot archive document: Document must be in Completed stage");
            return;
        }

        // Show archive dialog
        var dialog = new ArchiveDocumentDialog(
            Document.Subject,
            Document.ReferenceNumber);

        var result = await dialog.ShowDialog<bool>(OwnerWindow);

        if (result && dialog.Result != null)
        {
            try
            {
                var archiveService = ServiceLocator.GetService<IArchiveService>();
                await archiveService.ArchiveAsync(
                    Document.Id,
                    dialog.Result.Reason,
                    dialog.Result.RetentionPolicyMonths);

                // Reload document to reflect archived state
                await RefreshDocumentAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to archive document: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Opens the print barcode label dialog for this document.
    /// </summary>
    [RelayCommand]
    private async Task PrintBarcodeLabelAsync()
    {
        if (Document == null || string.IsNullOrEmpty(Document.Barcode) || OwnerWindow == null)
            return;

        var dialog = new PrintBarcodeLabelDialog();
        dialog.DataContext = new PrintBarcodeLabelViewModel(
            Document.Id,
            Document.Barcode,
            Document.Subject);

        await dialog.ShowDialog(OwnerWindow);
    }

    /// <summary>
    /// Accepts a suggested related document link.
    /// </summary>
    [RelayCommand]
    private async Task AcceptSuggestion(RelatedDocumentItem item)
    {
        var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
        await linkingService.CreateLinkAsync(DocumentId, item.DocumentId, LinkType.Related);
        await LoadRelatedDocumentsAsync();
    }

    /// <summary>
    /// Removes a related document link.
    /// </summary>
    [RelayCommand]
    private async Task RemoveLink(RelatedDocumentItem item)
    {
        if (item.LinkId == null) return;
        var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
        await linkingService.DeleteLinkAsync(item.LinkId.Value);
        await LoadRelatedDocumentsAsync();
    }

    /// <summary>
    /// Shows the link document dialog and creates a manual link.
    /// </summary>
    [RelayCommand]
    private async Task AddManualLink()
    {
        if (ShowLinkDocumentDialog == null) return;

        var result = await ShowLinkDocumentDialog(DocumentId);

        if (result.Item1.HasValue)
        {
            var linkingService = ServiceLocator.GetService<IDocumentLinkingService>();
            await linkingService.CreateLinkAsync(
                DocumentId,
                result.Item1.Value,
                result.Item2 ?? LinkType.Related
            );
            await LoadRelatedDocumentsAsync();
        }
    }

    // --- Key Methods ---

    /// <summary>
    /// Loads the document and initializes all sub-panels.
    /// </summary>
    private async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            Document = await _documentService.GetByIdAsync(DocumentId);
            if (Document != null)
            {
                OnPropertyChanged(nameof(IsOverdue));
                OnPropertyChanged(nameof(HasFollowUp));
                OnPropertyChanged(nameof(CanArchiveDocument));
                _ = LoadWorkflowPanelAsync();
                _ = LoadSignaturePanelAsync();
                _ = LoadRelatedDocumentsAsync();
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Loads the workflow panel for the current document.
    /// </summary>
    private async Task LoadWorkflowPanelAsync()
    {
        // Unsubscribe old handlers to prevent memory leaks
        if (WorkflowPanel != null)
        {
            WorkflowPanel.OnTransitionCompleted -= _onWorkflowTransition;
            WorkflowPanel.OnAssignmentCompleted -= _onWorkflowAssignment;
        }

        if (Document == null)
        {
            WorkflowPanel = null;
            return;
        }

        var workflowService = ServiceLocator.GetService<IWorkflowService>();
        if (workflowService == null) return;

        WorkflowPanel = new WorkflowPanelViewModel(workflowService);
        WorkflowPanel.OnTransitionCompleted += _onWorkflowTransition;
        WorkflowPanel.OnAssignmentCompleted += _onWorkflowAssignment;

        // Get assignee from active assignment if any
        var assignee = Document.WorkflowAssignments?.FirstOrDefault(a => a.IsActive)?.AssignedToDisplayName;

        await WorkflowPanel.LoadAsync(
            Document.Id,
            Document.WorkflowStage.ToString(),
            assignee);
    }

    /// <summary>
    /// Loads the signature panel for the current document.
    /// </summary>
    private async Task LoadSignaturePanelAsync()
    {
        // Unsubscribe old handlers to prevent memory leaks
        if (SignaturePanel != null)
        {
            SignaturePanel.SignatureRequested -= OnSignatureRequested;
            SignaturePanel.RejectRequested -= OnRejectRequested;
            SignaturePanel.AddSignatureRequested -= OnAddSignatureRequested;
        }

        if (Document == null)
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

        await SignaturePanel.LoadSignaturesAsync(Document.Id);
    }

    // --- Signature event handlers ---

    private async void OnSignatureRequested(object? sender, EcsFileNet.Shared.DTOs.DocumentSignatureDto signature)
    {
        try
        {
            if (OwnerWindow == null) return;

            var authService = ServiceLocator.GetService<IAuthenticationService>();
            var currentUserDisplayName = authService?.GetDisplayName() ?? "";

            var dialog = new SignDocumentDialog(signature, currentUserDisplayName);
            var result = await dialog.ShowDialog<bool>(OwnerWindow);

            if (result && dialog.Result != null)
            {
                var signatureService = ServiceLocator.GetService<ISignatureService>();
                if (signatureService != null)
                {
                    await signatureService.CaptureSignatureAsync(signature.Id, dialog.Result);
                    await SignaturePanel!.RefreshAsync();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to capture signature: {ex.Message}");
        }
    }

    private async void OnRejectRequested(object? sender, EcsFileNet.Shared.DTOs.DocumentSignatureDto signature)
    {
        try
        {
            if (OwnerWindow == null) return;

            var dialog = new RejectSignatureDialog(signature);
            var result = await dialog.ShowDialog<bool>(OwnerWindow);

            if (result && !string.IsNullOrWhiteSpace(dialog.RejectionReason))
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
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to reject signature: {ex.Message}");
        }
    }

    private async void OnAddSignatureRequested(object? sender, EventArgs e)
    {
        try
        {
            if (Document == null || OwnerWindow == null || SignaturePanel == null) return;

            var existingCount = SignaturePanel.Signatures?.Count ?? 0;
            var dialog = new AddSignatureDialog(existingCount);
            var result = await dialog.ShowDialog<bool>(OwnerWindow);

            if (result && dialog.Result != null)
            {
                var signatureService = ServiceLocator.GetService<ISignatureService>();
                if (signatureService != null)
                {
                    await signatureService.CreateSignatureRequirementAsync(Document.Id, dialog.Result);
                    await SignaturePanel.RefreshAsync();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to add signature requirement: {ex.Message}");
        }
    }

    // --- Related documents ---

    /// <summary>
    /// Loads related documents, suggestions, and keywords for the current document.
    /// </summary>
    private async Task LoadRelatedDocumentsAsync()
    {
        if (Document == null)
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
            var links = await linkingService.GetLinksForDocumentAsync(Document.Id);
            RelatedDocuments.Clear();
            foreach (var link in links)
            {
                var otherDoc = link.SourceDocumentId == Document.Id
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
            var suggestions = await linkingService.GetSuggestionsAsync(Document.Id);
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
            var keywords = await linkingService.GetKeywordsAsync(Document.Id);
            DocumentKeywords.Clear();
            foreach (var k in keywords)
                DocumentKeywords.Add(k);
        }
        finally
        {
            IsLoadingRelated = false;
        }
    }

    /// <summary>
    /// Reloads the document from the service and updates all computed properties.
    /// </summary>
    public async Task RefreshDocumentAsync()
    {
        var updated = await _documentService.GetByIdAsync(DocumentId);
        if (updated != null)
        {
            Document = updated;
            OnPropertyChanged(nameof(IsOverdue));
            OnPropertyChanged(nameof(HasFollowUp));
            OnPropertyChanged(nameof(CanArchiveDocument));
        }
    }
}
