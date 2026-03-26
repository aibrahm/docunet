using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// Dialog for adding a new signature requirement to a document.
/// </summary>
public partial class AddSignatureDialog : Window
{
    /// <summary>
    /// The result if the user confirmed, or null if cancelled.
    /// </summary>
    public CreateSignatureRequest? Result { get; private set; }

    /// <summary>
    /// The current number of existing signatures (used to set OrderIndex).
    /// </summary>
    private readonly int _nextOrderIndex;

    public AddSignatureDialog()
    {
        InitializeComponent();
        AddButton.IsEnabled = false;
    }

    public AddSignatureDialog(int existingSignatureCount) : this()
    {
        _nextOrderIndex = existingSignatureCount;

        // Wire up validation
        UsernameBox.TextChanged += OnTextChanged;
        DisplayNameBox.TextChanged += OnTextChanged;
        UpdateAddButtonState();
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateAddButtonState();
    }

    private void UpdateAddButtonState()
    {
        AddButton.IsEnabled = !string.IsNullOrWhiteSpace(UsernameBox.Text)
                              && !string.IsNullOrWhiteSpace(DisplayNameBox.Text);
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameBox.Text) || string.IsNullOrWhiteSpace(DisplayNameBox.Text))
            return;

        var role = (RoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Approver";

        Result = new CreateSignatureRequest(
            RequiredRole: role,
            OrderIndex: _nextOrderIndex,
            PageNumber: null,
            X: null,
            Y: null,
            Width: 200,
            Height: 50,
            AssignedToUsername: UsernameBox.Text.Trim(),
            AssignedToDisplayName: DisplayNameBox.Text.Trim(),
            AssignmentNotes: string.IsNullOrWhiteSpace(NotesBox.Text) ? null : NotesBox.Text.Trim()
        );

        Close(true);
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Result = null;
        Close(false);
    }
}
