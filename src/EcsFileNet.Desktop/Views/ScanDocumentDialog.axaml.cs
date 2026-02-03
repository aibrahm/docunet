using System;
using Avalonia.Controls;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for scanning documents using connected scanners or file import fallback.
/// </summary>
public partial class ScanDocumentDialog : Window
{
    public ScanDocumentViewModel ViewModel { get; private set; }

    /// <summary>
    /// Parameterless constructor for design-time support.
    /// </summary>
    public ScanDocumentDialog()
    {
        ViewModel = new ScanDocumentViewModel();
        DataContext = ViewModel;

        InitializeComponent();

        // Wire up close action
        ViewModel.CloseDialog = Close;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        await ViewModel.LoadScannersCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// Gets the scan result if the dialog was confirmed.
    /// </summary>
    public ScanResult? Result => ViewModel.DialogResult ? ViewModel.Result : null;
}
