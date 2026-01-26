using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Shared.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class NewDocumentDialogViewModel : ViewModelBase
{
    private readonly IDocumentService _documentService;
    private readonly ICategoryService _categoryService;
    private readonly ISourceEntityService? _sourceEntityService;

    public NewDocumentDialogViewModel()
    {
        _documentService = ServiceLocator.GetService<IDocumentService>();
        _categoryService = ServiceLocator.GetService<ICategoryService>();
        _sourceEntityService = ServiceLocator.GetServiceOrDefault<ISourceEntityService>();

        CreateCommand = new AsyncRelayCommand(CreateAsync, CanCreate);
        BrowseCommand = new RelayCommand(Browse);

        ReceivedDate = DateTimeOffset.Now;
        _ = LoadDataAsync();
    }

    // Static enum collections for ComboBoxes
    public static IEnumerable<DocumentType> DocumentTypes => Enum.GetValues<DocumentType>();
    public static IEnumerable<DocumentSubType> SubTypes => Enum.GetValues<DocumentSubType>();
    public static IEnumerable<UrgencyLevel> UrgencyLevels => Enum.GetValues<UrgencyLevel>();
    public static IEnumerable<ConfidentialityLevel> ConfidentialityLevels => Enum.GetValues<ConfidentialityLevel>();

    // Observable properties
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    private string _subject = string.Empty;

    [ObservableProperty]
    private string _sender = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    private Category? _selectedCategory;

    [ObservableProperty]
    private DateTimeOffset? _receivedDate;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private bool _isCreating;

    [ObservableProperty]
    private string? _errorMessage;

    // Extended metadata properties (Phase 8)
    [ObservableProperty]
    private DocumentType _documentType = DocumentType.Incoming;

    [ObservableProperty]
    private DocumentSubType _subType = DocumentSubType.General;

    [ObservableProperty]
    private SourceEntity? _selectedSourceEntity;

    [ObservableProperty]
    private ObservableCollection<SourceEntity> _sourceEntities = new();

    [ObservableProperty]
    private UrgencyLevel _urgency = UrgencyLevel.Normal;

    [ObservableProperty]
    private ConfidentialityLevel _confidentiality = ConfidentialityLevel.Public;

    [ObservableProperty]
    private string? _responsiblePersonName;

    [ObservableProperty]
    private string? _responsiblePersonPhone;

    [ObservableProperty]
    private string? _responsiblePersonEmail;

    [ObservableProperty]
    private DateTimeOffset? _registrationDate;

    [ObservableProperty]
    private DateTimeOffset? _expectedCompletionDate;

    [ObservableProperty]
    private DateTimeOffset? _followUpDate;

    [ObservableProperty]
    private string? _notes;

    // Result
    public Document? CreatedDocument { get; private set; }
    public bool DialogResult { get; private set; }

    // Action to close dialog (set by view)
    public Action? CloseDialog { get; set; }

    // Action to open file picker (set by view)
    public Func<Task<string?>>? OpenFilePicker { get; set; }

    // Commands
    public IAsyncRelayCommand CreateCommand { get; }
    public IRelayCommand BrowseCommand { get; }

    private async Task LoadDataAsync()
    {
        // Load categories
        var cats = await _categoryService.GetActiveAsync();
        Categories = new ObservableCollection<Category>(cats);
        if (Categories.Count > 0)
            SelectedCategory = Categories[0];

        // Load source entities if service is available
        if (_sourceEntityService != null)
        {
            try
            {
                var entities = await _sourceEntityService.GetActiveAsync();
                SourceEntities = new ObservableCollection<SourceEntity>(entities);
            }
            catch
            {
                // Ignore errors loading source entities - they're optional
            }
        }
    }

    private bool CanCreate()
    {
        return !string.IsNullOrWhiteSpace(Subject) &&
               SelectedCategory != null &&
               !string.IsNullOrWhiteSpace(FilePath) &&
               File.Exists(FilePath);
    }

    private void Browse()
    {
        // View will handle actual file picker
        _ = BrowseAsync();
    }

    private async Task BrowseAsync()
    {
        if (OpenFilePicker == null) return;

        var path = await OpenFilePicker();
        if (!string.IsNullOrEmpty(path))
        {
            FilePath = path;
            FileName = Path.GetFileName(path);
        }
    }

    private async Task CreateAsync()
    {
        if (!CanCreate()) return;

        IsCreating = true;
        ErrorMessage = null;

        try
        {
            // Open file stream
            await using var fileStream = File.OpenRead(FilePath);
            var originalFileName = Path.GetFileName(FilePath);

            // Create document request with extended metadata
            var request = new CreateDocumentRequest(
                Subject: Subject,
                CategoryId: SelectedCategory!.Id,
                Sender: string.IsNullOrWhiteSpace(Sender) ? null : Sender,
                ReceivedDate: ReceivedDate?.DateTime ?? DateTime.Today,
                IsOutgoing: DocumentType == DocumentType.Outgoing,
                ParentDocumentId: null,
                InitialFileContent: fileStream,
                InitialFileName: originalFileName,
                // Extended metadata (Phase 8)
                DocumentType: DocumentType,
                SubType: SubType,
                SourceEntityId: SelectedSourceEntity?.Id,
                Urgency: Urgency,
                Confidentiality: Confidentiality,
                ResponsiblePersonName: string.IsNullOrWhiteSpace(ResponsiblePersonName) ? null : ResponsiblePersonName,
                ResponsiblePersonPhone: string.IsNullOrWhiteSpace(ResponsiblePersonPhone) ? null : ResponsiblePersonPhone,
                ResponsiblePersonEmail: string.IsNullOrWhiteSpace(ResponsiblePersonEmail) ? null : ResponsiblePersonEmail,
                RegistrationDate: RegistrationDate?.DateTime,
                ExpectedCompletionDate: ExpectedCompletionDate?.DateTime,
                FollowUpDate: FollowUpDate?.DateTime,
                Notes: string.IsNullOrWhiteSpace(Notes) ? null : Notes
            );

            CreatedDocument = await _documentService.CreateAsync(request);

            DialogResult = true;
            CloseDialog?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to create document: {ex.Message}";
        }
        finally
        {
            IsCreating = false;
        }
    }

    public void Cancel()
    {
        DialogResult = false;
        CloseDialog?.Invoke();
    }
}
