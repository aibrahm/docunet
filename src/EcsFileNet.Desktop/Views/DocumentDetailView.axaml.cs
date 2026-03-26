using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Shared.Models;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

public partial class DocumentDetailView : UserControl
{
    public DocumentDetailView()
    {
        InitializeComponent();

        DataContextChanged += (s, e) =>
        {
            if (DataContext is DocumentDetailViewModel vm)
            {
                vm.ShowLinkDocumentDialog = ShowLinkDocumentDialogAsync;
            }
        };

        AttachedToVisualTree += (s, e) =>
        {
            if (DataContext is DocumentDetailViewModel vm)
            {
                vm.OwnerWindow = TopLevel.GetTopLevel(this) as Window;
            }
        };
    }

    private async Task<(Guid?, LinkType?)> ShowLinkDocumentDialogAsync(Guid sourceDocumentId)
    {
        var dialog = new LinkDocumentDialog(sourceDocumentId);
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
