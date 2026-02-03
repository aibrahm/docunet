using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for rejecting a signature request with a reason.
/// </summary>
public partial class RejectSignatureDialog : Window
{
    private readonly DocumentSignatureDto _signature;

    /// <summary>
    /// The rejection reason result, or null if cancelled.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Parameterless constructor for design-time support.
    /// </summary>
    public RejectSignatureDialog()
    {
        InitializeComponent();
        _signature = null!;
        RejectButton.IsEnabled = false;
    }

    /// <summary>
    /// Creates a new reject signature dialog for the specified signature.
    /// </summary>
    /// <param name="signature">The signature to reject.</param>
    public RejectSignatureDialog(DocumentSignatureDto signature) : this()
    {
        _signature = signature;
        RoleText.Text = $"Role: {signature.RequiredRole}";

        // Wire up validation
        ReasonBox.TextChanged += OnTextChanged;
        UpdateRejectButtonState();
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateRejectButtonState();
    }

    private void UpdateRejectButtonState()
    {
        RejectButton.IsEnabled = !string.IsNullOrWhiteSpace(ReasonBox.Text);
    }

    private void OnRejectClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ReasonBox.Text))
            return;

        RejectionReason = ReasonBox.Text.Trim();
        Close(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        RejectionReason = null;
        Close(false);
    }
}
