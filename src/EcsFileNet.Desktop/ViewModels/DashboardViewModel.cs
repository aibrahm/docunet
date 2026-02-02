using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the Dashboard view, displaying deadline summary and alerts.
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authService;
    private readonly IDeadlineService? _deadlineService;

    [ObservableProperty]
    private int _overdueCount;

    [ObservableProperty]
    private int _dueSoonCount;

    [ObservableProperty]
    private int _followUpCount;

    [ObservableProperty]
    private int _myAssignmentsCount;

    [ObservableProperty]
    private ObservableCollection<DeadlineAlertDto> _alerts = [];

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string _welcomeMessage = "Welcome to ECS FileNet";

    public DashboardViewModel()
    {
        _authService = ServiceLocator.GetService<IAuthenticationService>();
        _deadlineService = ServiceLocator.GetServiceOrDefault<IDeadlineService>();

        // Set initial welcome message with user name
        WelcomeMessage = $"Welcome, {_authService.GetDisplayName()}!";
    }

    public DashboardViewModel(IAuthenticationService authService, IDeadlineService deadlineService)
    {
        _authService = authService;
        _deadlineService = deadlineService;
        WelcomeMessage = $"Welcome, {_authService.GetDisplayName()}!";
    }

    public string Title => "Dashboard";
    public string UserRoles => $"Roles: {string.Join(", ", _authService.GetRoles())}";

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (_deadlineService == null)
        {
            WelcomeMessage = "Dashboard unavailable - service not configured";
            return;
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var summary = await _deadlineService.GetSummaryAsync();

            OverdueCount = summary.OverdueCount;
            DueSoonCount = summary.DueSoonCount;
            FollowUpCount = summary.FollowUpCount;
            MyAssignmentsCount = summary.MyAssignmentsCount;
            Alerts = new ObservableCollection<DeadlineAlertDto>(summary.Alerts);

            // Update welcome message based on status
            var displayName = _authService.GetDisplayName();
            if (summary.OverdueCount > 0)
            {
                WelcomeMessage = $"{displayName}, you have {summary.OverdueCount} overdue document(s)";
            }
            else if (summary.DueSoonCount > 0)
            {
                WelcomeMessage = $"{displayName}, {summary.DueSoonCount} document(s) due soon";
            }
            else if (summary.MyAssignmentsCount > 0)
            {
                WelcomeMessage = $"{displayName}, you have {summary.MyAssignmentsCount} assigned document(s)";
            }
            else
            {
                WelcomeMessage = $"Welcome, {displayName}! All caught up.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load dashboard: {ex.Message}";
            WelcomeMessage = $"Welcome, {_authService.GetDisplayName()}!";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
