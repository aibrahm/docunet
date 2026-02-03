using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the signature panel that displays signature requirements and status.
/// </summary>
public partial class SignaturePanelViewModel : ObservableObject
{
    private readonly ISignatureService _signatureService;
    private readonly IAuthenticationService _authService;
    private Guid _documentId;

    [ObservableProperty]
    private ObservableCollection<DocumentSignatureDto> _signatures = new();

    [ObservableProperty]
    private SignatureSummaryDto? _summary;

    [ObservableProperty]
    private DocumentSignatureDto? _selectedSignature;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _currentUsername = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>
    /// Event raised when a signature action is requested.
    /// </summary>
    public event EventHandler<DocumentSignatureDto>? SignatureRequested;

    /// <summary>
    /// Event raised when a rejection action is requested.
    /// </summary>
    public event EventHandler<DocumentSignatureDto>? RejectRequested;

    /// <summary>
    /// Event raised when adding a new signature requirement is requested.
    /// </summary>
    public event EventHandler? AddSignatureRequested;

    public SignaturePanelViewModel(ISignatureService signatureService, IAuthenticationService authService)
    {
        _signatureService = signatureService;
        _authService = authService;
        CurrentUsername = _authService.GetUserName() ?? "";
    }

    /// <summary>
    /// Loads signatures for the specified document.
    /// </summary>
    public async Task LoadSignaturesAsync(Guid documentId)
    {
        _documentId = documentId;
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var signatures = await _signatureService.GetSignaturesAsync(documentId);
            Signatures = new ObservableCollection<DocumentSignatureDto>(signatures);

            Summary = await _signatureService.GetSignatureSummaryAsync(documentId);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load signatures: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Checks if the current user can sign the given signature.
    /// </summary>
    public bool CanSign(DocumentSignatureDto signature)
    {
        return signature.Status == "Pending" &&
               string.Equals(signature.AssignedToUsername, _currentUsername, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Initiates the sign process for a signature.
    /// </summary>
    [RelayCommand]
    private void Sign(DocumentSignatureDto signature)
    {
        SignatureRequested?.Invoke(this, signature);
    }

    /// <summary>
    /// Initiates the reject process for a signature.
    /// </summary>
    [RelayCommand]
    private void Reject(DocumentSignatureDto signature)
    {
        RejectRequested?.Invoke(this, signature);
    }

    /// <summary>
    /// Initiates adding a new signature requirement.
    /// </summary>
    [RelayCommand]
    private void AddSignature()
    {
        AddSignatureRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Refreshes the signature list.
    /// </summary>
    public async Task RefreshAsync()
    {
        if (_documentId != Guid.Empty)
        {
            await LoadSignaturesAsync(_documentId);
        }
    }
}
