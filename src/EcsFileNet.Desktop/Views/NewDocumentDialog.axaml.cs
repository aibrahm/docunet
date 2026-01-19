using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

public partial class NewDocumentDialog : Window
{
    public NewDocumentDialog()
    {
        InitializeComponent();

        // Wire up view model actions
        if (DataContext is NewDocumentDialogViewModel vm)
        {
            SetupViewModel(vm);
        }

        DataContextChanged += (s, e) =>
        {
            if (DataContext is NewDocumentDialogViewModel viewModel)
            {
                SetupViewModel(viewModel);
            }
        };
    }

    private void SetupViewModel(NewDocumentDialogViewModel vm)
    {
        vm.CloseDialog = () => Close();
        vm.OpenFilePicker = OpenFilePickerAsync;
    }

    private async Task<string?> OpenFilePickerAsync()
    {
        var storageProvider = StorageProvider;

        var options = new FilePickerOpenOptions
        {
            Title = "Select Document File",
            AllowMultiple = false,
            FileTypeFilter = new List<FilePickerFileType>
            {
                new("Document Files")
                {
                    Patterns = new[] { "*.pdf", "*.jpg", "*.jpeg", "*.png", "*.tif", "*.tiff", "*.bmp" }
                },
                new("PDF Files") { Patterns = new[] { "*.pdf" } },
                new("Image Files") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.tif", "*.tiff", "*.bmp" } },
                new("All Files") { Patterns = new[] { "*.*" } }
            }
        };

        var result = await storageProvider.OpenFilePickerAsync(options);

        if (result.Count > 0)
        {
            return result[0].Path.LocalPath;
        }

        return null;
    }

    private void OnCancel(object? sender, RoutedEventArgs e)
    {
        if (DataContext is NewDocumentDialogViewModel vm)
        {
            vm.Cancel();
        }
    }
}
