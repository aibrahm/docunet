using Avalonia.Controls;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

/// <summary>
/// View for browsing and managing archived documents.
/// </summary>
public partial class ArchiveView : UserControl
{
    public ArchiveView()
    {
        InitializeComponent();
        DataContext = new ArchiveViewModel();
    }
}
