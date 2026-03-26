using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Resources;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, IDisposable
{
    private readonly ILocalizationService _localizationService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDashboardSelected))]
    [NotifyPropertyChangedFor(nameof(IsDocumentsSelected))]
    [NotifyPropertyChangedFor(nameof(IsSearchSelected))]
    [NotifyPropertyChangedFor(nameof(IsArchiveSelected))]
    private ViewModelBase? _currentView;

    public bool IsDashboardSelected => CurrentView is DashboardViewModel;
    public bool IsDocumentsSelected => CurrentView is DocumentsViewModel or DocumentDetailViewModel;
    public bool IsSearchSelected => CurrentView is SearchViewModel;
    public bool IsArchiveSelected => CurrentView is ArchiveViewModel;

    /// <summary>
    /// Gets the current FlowDirection for RTL/LTR layout.
    /// </summary>
    public FlowDirection CurrentFlowDirection => _localizationService.CurrentFlowDirection;

    /// <summary>
    /// Gets the text for the language toggle button.
    /// Shows the opposite language to switch to.
    /// </summary>
    public string LanguageButtonText => _localizationService.CurrentLanguage == "ar" ? "English" : "العربية";

    // Navigation labels - dynamically updated when language changes
    public string AppTitle => Resources.Resources.AppTitle;
    public string DashboardLabel => Resources.Resources.Dashboard;
    public string DocumentsLabel => Resources.Resources.Documents;
    public string SearchLabel => Resources.Resources.Search;
    public string ArchiveLabel => Resources.Resources.Archive;
    public string SettingsLabel => Resources.Resources.Settings;
    public string ComingSoonLabel => Resources.Resources.ComingSoon;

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

        // Update navigation labels
        OnPropertyChanged(nameof(AppTitle));
        OnPropertyChanged(nameof(DashboardLabel));
        OnPropertyChanged(nameof(DocumentsLabel));
        OnPropertyChanged(nameof(SearchLabel));
        OnPropertyChanged(nameof(ArchiveLabel));
        OnPropertyChanged(nameof(SettingsLabel));
        OnPropertyChanged(nameof(ComingSoonLabel));

        // Recreate current view to reload localized strings
        // x:Static bindings are resolved at load time, so views must be recreated
        RefreshCurrentView();
    }

    private void RefreshCurrentView()
    {
        CurrentView = CurrentView switch
        {
            DashboardViewModel => new DashboardViewModel(),
            DocumentsViewModel => new DocumentsViewModel(),
            DocumentDetailViewModel d => new DocumentDetailViewModel(d.DocumentId) { CloseAction = d.CloseAction },
            SearchViewModel => new SearchViewModel(),
            ArchiveViewModel => new ArchiveViewModel(),
            _ => CurrentView
        };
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
            "Archive" => new ArchiveViewModel(),
            _ => CurrentView
        };
    }

    public void Dispose()
    {
        _localizationService.LanguageChanged -= OnLanguageChanged;
    }
}
