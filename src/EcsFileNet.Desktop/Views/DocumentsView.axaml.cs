using System;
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
                vm.ShowLinkDocumentDialog = ShowLinkDocumentDialogAsync;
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

    private async Task<(Guid?, LinkType?)> ShowLinkDocumentDialogAsync(Guid sourceDocumentId)
    {
        var dialog = new LinkDocumentDialog(sourceDocumentId);

        // Find the parent window
        var parentWindow = TopLevel.GetTopLevel(this) as Window;
        if (parentWindow != null)
        {
            await dialog.ShowDialog(parentWindow);
        }

        if (dialog.ViewModel.DialogResult)
        {
            return (dialog.ViewModel.ResultDocumentId, dialog.ViewModel.ResultLinkType);
        }

        return (null, null);
    }
}
