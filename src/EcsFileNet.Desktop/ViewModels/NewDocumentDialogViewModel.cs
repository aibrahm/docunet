using System;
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

    public NewDocumentDialogViewModel()
    {
        _documentService = ServiceLocator.GetService<IDocumentService>();
        _categoryService = ServiceLocator.GetService<ICategoryService>();

        CreateCommand = new AsyncRelayCommand(CreateAsync, CanCreate);
        BrowseCommand = new RelayCommand(Browse);

        _ = LoadDataAsync();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    private string _subject = string.Empty;

    [ObservableProperty]
    private string _sender = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    private Category? _selectedCategory;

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

    [ObservableProperty]
    private bool _enableOcr = true;

    [ObservableProperty]
    private OcrRegionEditorViewModel? _ocrRegionEditor;

    // Result
    public Document? CreatedDocument { get; private set; }
    public bool DialogResult { get; private set; }

    // Actions set by view
    public Action? CloseDialog { get; set; }
    public Func<Task<string?>>? OpenFilePicker { get; set; }

    // Commands
    public IAsyncRelayCommand CreateCommand { get; }
    public IRelayCommand BrowseCommand { get; }

    partial void OnEnableOcrChanged(bool value)
    {
        if (!value)
        {
            OcrRegionEditor = null;
        }
        else if (!string.IsNullOrEmpty(FilePath) && File.Exists(FilePath))
        {
            _ = InitOcrEditorAsync(FilePath);
        }
    }

    private async Task LoadDataAsync()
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

    private void Browse() => _ = BrowseAsync();

    private async Task BrowseAsync()
    {
        if (OpenFilePicker == null) return;
        var path = await OpenFilePicker();
        if (!string.IsNullOrEmpty(path))
        {
            FilePath = path;
            FileName = Path.GetFileName(path);

            if (EnableOcr)
            {
                await InitOcrEditorAsync(path);
            }
        }
    }

    private async Task InitOcrEditorAsync(string path)
    {
        try
        {
            var editor = new OcrRegionEditorViewModel();
            await editor.LoadFileAsync(path);
            OcrRegionEditor = editor;
        }
        catch
        {
            // Preview is optional — don't block the dialog
            OcrRegionEditor = null;
        }
    }

    private async Task CreateAsync()
    {
        if (!CanCreate()) return;

        IsCreating = true;
        ErrorMessage = null;

        try
        {
            await using var fileStream = File.OpenRead(FilePath);

            var regions = EnableOcr && OcrRegionEditor?.OcrRegions.Count > 0
                ? OcrRegionEditor.OcrRegions.ToList()
                : null;

            var request = new CreateDocumentRequest(
                Subject: Subject,
                CategoryId: SelectedCategory!.Id,
                Sender: string.IsNullOrWhiteSpace(Sender) ? null : Sender,
                ReceivedDate: DateTime.Today,
                IsOutgoing: false,
                InitialFileContent: fileStream,
                InitialFileName: Path.GetFileName(FilePath),
                EnableOcr: EnableOcr,
                OcrRegions: regions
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
