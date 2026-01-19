using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class NewDocumentDialogViewModel : ViewModelBase
{
    private readonly IDocumentService _documentService;
    private readonly ICategoryService _categoryService;

    public NewDocumentDialogViewModel()
    {
        _documentService = ServiceLocator.GetService<IDocumentService>();
        _categoryService = ServiceLocator.GetService<ICategoryService>();

        CreateCommand = new AsyncRelayCommand(CreateAsync, CanCreate);
        BrowseCommand = new RelayCommand(Browse);

        ReceivedDate = DateTimeOffset.Now;
        _ = LoadCategoriesAsync();
    }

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

    private async Task LoadCategoriesAsync()
    {
        var cats = await _categoryService.GetActiveAsync();
        Categories = new ObservableCollection<Category>(cats);
        if (Categories.Count > 0)
            SelectedCategory = Categories[0];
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

            // Create document request
            var request = new CreateDocumentRequest(
                Subject: Subject,
                CategoryId: SelectedCategory!.Id,
                Sender: string.IsNullOrWhiteSpace(Sender) ? null : Sender,
                ReceivedDate: ReceivedDate?.DateTime ?? DateTime.Today,
                IsOutgoing: false,
                ParentDocumentId: null,
                InitialFileContent: fileStream,
                InitialFileName: originalFileName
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
