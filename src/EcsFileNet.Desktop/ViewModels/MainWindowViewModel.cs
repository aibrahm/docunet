using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ILocalizationService _localizationService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDashboardSelected))]
    [NotifyPropertyChangedFor(nameof(IsDocumentsSelected))]
    [NotifyPropertyChangedFor(nameof(IsSearchSelected))]
    private ViewModelBase? _currentView;

    public bool IsDashboardSelected => CurrentView is DashboardViewModel;
    public bool IsDocumentsSelected => CurrentView is DocumentsViewModel;
    public bool IsSearchSelected => CurrentView is SearchViewModel;

    /// <summary>
    /// Gets the current FlowDirection for RTL/LTR layout.
    /// </summary>
    public FlowDirection CurrentFlowDirection => _localizationService.CurrentFlowDirection;

    /// <summary>
    /// Gets the text for the language toggle button.
    /// Shows the opposite language to switch to.
    /// </summary>
    public string LanguageButtonText => _localizationService.CurrentLanguage == "ar" ? "English" : "العربية";

    public MainWindowViewModel() : this(ServiceLocator.GetService<ILocalizationService>())
    {
    }

    public MainWindowViewModel(ILocalizationService localizationService)
    {
        _localizationService = localizationService;

        // Subscribe to language changes to update FlowDirection and button text
        _localizationService.LanguageChanged += OnLanguageChanged;

        // Default to Dashboard on startup
        CurrentView = new DashboardViewModel();
    }

    private void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(CurrentFlowDirection));
        OnPropertyChanged(nameof(LanguageButtonText));
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        var newLang = _localizationService.CurrentLanguage == "ar" ? "en" : "ar";
        _localizationService.SetLanguage(newLang);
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
