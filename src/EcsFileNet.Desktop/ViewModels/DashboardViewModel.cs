using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Shared.DTOs;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace EcsFileNet.Desktop.ViewModels;

/// <summary>
/// ViewModel for the Dashboard view, displaying deadline summary and alerts.
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authService;
    private readonly IDeadlineService? _deadlineService;
    private readonly IAnalyticsService? _analyticsService;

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

    // Analytics summary stats
    [ObservableProperty]
    private int _totalDocuments;

    [ObservableProperty]
    private int _documentsThisMonth;

    [ObservableProperty]
    private int _documentsThisWeek;

    // Chart series for LiveCharts2
    [ObservableProperty]
    private ISeries[] _stageSeries = [];

    [ObservableProperty]
    private ISeries[] _typeSeries = [];

    [ObservableProperty]
    private ISeries[] _sourceSeries = [];

    [ObservableProperty]
    private Axis[] _typeXAxes = [];

    [ObservableProperty]
    private Axis[] _sourceXAxes = [];

    [ObservableProperty]
    private Axis[] _sourceYAxes = [];

    public DashboardViewModel()
    {
        _authService = ServiceLocator.GetService<IAuthenticationService>();
        _deadlineService = ServiceLocator.GetServiceOrDefault<IDeadlineService>();
        _analyticsService = ServiceLocator.GetServiceOrDefault<IAnalyticsService>();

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

    /// <summary>
    /// Converts PascalCase to human-readable text with spaces.
    /// E.g., "PendingReview" → "Pending Review"
    /// </summary>
    private static string ToHumanReadable(string pascalCase)
    {
        if (string.IsNullOrEmpty(pascalCase)) return pascalCase;
        return Regex.Replace(pascalCase, "(?<!^)([A-Z])", " $1");
    }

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

            // Load analytics for charts
            if (_analyticsService != null)
            {
                var analytics = await _analyticsService.GetOverviewAsync();
                if (analytics != null)
                {
                    TotalDocuments = analytics.TotalDocuments;
                    DocumentsThisMonth = analytics.DocumentsThisMonth;
                    DocumentsThisWeek = analytics.DocumentsThisWeek;

                    // Pie chart for workflow stages (excluding zero counts)
                    StageSeries = analytics.ByStage
                        .Where(s => s.Count > 0)
                        .Select(s => new PieSeries<int>
                        {
                            Values = new[] { s.Count },
                            Name = ToHumanReadable(s.Stage),
                            DataLabelsPaint = new SolidColorPaint(SKColors.White),
                            DataLabelsSize = 12,
                            DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                            DataLabelsFormatter = _ => $"{ToHumanReadable(s.Stage)}: {s.Count}"
                        })
                        .ToArray<ISeries>();

                    // Bar chart for document types
                    TypeSeries = new ISeries[]
                    {
                        new ColumnSeries<int>
                        {
                            Values = analytics.ByType.Select(t => t.Count).ToArray(),
                            Name = "Documents",
                            Fill = new SolidColorPaint(SKColor.Parse("#0078D4"))
                        }
                    };

                    TypeXAxes = new Axis[]
                    {
                        new Axis
                        {
                            Labels = analytics.ByType.Select(t => ToHumanReadable(t.Type)).ToArray()
                        }
                    };

                    // Bar chart for top sources
                    var topSources = analytics.TopSources.Take(5).ToList();
                    SourceSeries = new ISeries[]
                    {
                        new RowSeries<int>
                        {
                            Values = topSources.Select(s => s.Count).ToArray(),
                            Name = "Documents",
                            Fill = new SolidColorPaint(SKColor.Parse("#107C10"))
                        }
                    };

                    SourceYAxes = new Axis[]
                    {
                        new Axis
                        {
                            Labels = topSources.Select(s => s.EntityName.Length > 20
                                ? s.EntityName[..17] + "..."
                                : s.EntityName).ToArray(),
                            TextSize = 11
                        }
                    };

                    SourceXAxes = new Axis[]
                    {
                        new Axis { MinLimit = 0 }
                    };
                }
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
