using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for searching and linking documents manually.
/// </summary>
public partial class LinkDocumentDialog : Window
{
    public LinkDocumentDialogViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// Parameterless constructor for design-time support.
    /// </summary>
    public LinkDocumentDialog() : this(Guid.Empty)
    {
    }

    public LinkDocumentDialog(Guid sourceDocumentId)
    {
        ViewModel = new LinkDocumentDialogViewModel(sourceDocumentId);
        DataContext = ViewModel;

        InitializeComponent();

        // Wire up close action
        ViewModel.CloseDialog = Close;
    }

    private void OnCancel(object? sender, RoutedEventArgs e)
    {
        ViewModel.Cancel();
    }
}
