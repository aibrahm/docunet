using System.Threading.Tasks;
using Avalonia.Controls;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

public partial class DocumentsView : UserControl
{
    public DocumentsView()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (DataContext is DocumentsViewModel vm)
            {
                vm.ShowNewDocumentDialog = ShowNewDocumentDialogAsync;
            }
        };
    }

    private async Task<Document?> ShowNewDocumentDialogAsync()
    {
        var viewModel = new NewDocumentDialogViewModel();
        var dialog = new NewDocumentDialog
        {
            DataContext = viewModel
        };

        // Find the parent window
        var parentWindow = TopLevel.GetTopLevel(this) as Window;
        if (parentWindow != null)
        {
            await dialog.ShowDialog(parentWindow);
        }

        return viewModel.DialogResult ? viewModel.CreatedDocument : null;
    }
}
