using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EcsFileNet.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDashboardSelected))]
    [NotifyPropertyChangedFor(nameof(IsDocumentsSelected))]
    [NotifyPropertyChangedFor(nameof(IsSearchSelected))]
    private ViewModelBase? _currentView;

    public bool IsDashboardSelected => CurrentView is DashboardViewModel;
    public bool IsDocumentsSelected => CurrentView is DocumentsViewModel;
    public bool IsSearchSelected => CurrentView is SearchViewModel;

    public MainWindowViewModel()
    {
        // Default to Dashboard on startup
        CurrentView = new DashboardViewModel();
    }

    [RelayCommand]
    private void Navigate(string destination)
    {
        CurrentView = destination switch
        {
            "Dashboard" => new DashboardViewModel(),
            "Documents" => new DocumentsViewModel(),
            "Search" => new SearchViewModel(),
            _ => CurrentView
        };
    }
}
