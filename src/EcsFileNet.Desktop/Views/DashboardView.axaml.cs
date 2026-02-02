using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Desktop.ViewModels;

namespace EcsFileNet.Desktop.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Trigger deadline data load when the view becomes visible
        if (DataContext is DashboardViewModel vm)
        {
            _ = vm.LoadAsync();
        }
    }
}
