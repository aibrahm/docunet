using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for capturing a signature on a document.
/// Uses the SignaturePadControl for handwritten signature capture.
/// </summary>
public partial class SignDocumentDialog : Window
{
    private readonly DocumentSignatureDto _signature;

    /// <summary>
    /// The result of the signature capture, or null if cancelled.
    /// </summary>
    public CaptureSignatureRequest? Result { get; private set; }

    /// <summary>
    /// Parameterless constructor for design-time support.
    /// </summary>
    public SignDocumentDialog()
    {
        InitializeComponent();
        _signature = null!;
        SignButton.IsEnabled = false;
    }

    /// <summary>
    /// Creates a new sign document dialog for the specified signature.
    /// </summary>
    /// <param name="signature">The signature requirement to capture.</param>
    /// <param name="currentUserDisplayName">The current user's display name for pre-filling.</param>
    public SignDocumentDialog(DocumentSignatureDto signature, string currentUserDisplayName) : this()
    {
        _signature = signature;

        RoleText.Text = $"Signing as: {signature.RequiredRole}";
        AssigneeText.Text = $"Assigned to: {signature.AssignedToDisplayName}";
        SignerNameBox.Text = currentUserDisplayName;

        // Wire up validation for enabling/disabling sign button
        SignaturePad.SignatureChanged += OnValidationChanged;
        SignerNameBox.TextChanged += OnValidationChanged;

        UpdateSignButtonState();
    }

    private void OnValidationChanged(object? sender, EventArgs e)
    {
        UpdateSignButtonState();
    }

    private void UpdateSignButtonState()
    {
        SignButton.IsEnabled = SignaturePad.HasSignature && !string.IsNullOrWhiteSpace(SignerNameBox.Text);
    }

    private void OnSignClick(object? sender, RoutedEventArgs e)
    {
        var signatureBytes = SignaturePad.GetSignatureBytes();
        if (signatureBytes == null || string.IsNullOrWhiteSpace(SignerNameBox.Text))
            return;

        Result = new CaptureSignatureRequest(
            signatureBytes,
            SignerNameBox.Text.Trim(),
            string.IsNullOrWhiteSpace(SignerEmailBox.Text) ? null : SignerEmailBox.Text.Trim(),
            null, // Phone not collected in this dialog
            string.IsNullOrWhiteSpace(SignerNotesBox.Text) ? null : SignerNotesBox.Text.Trim()
        );

        Close(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close(false);
    }
}
