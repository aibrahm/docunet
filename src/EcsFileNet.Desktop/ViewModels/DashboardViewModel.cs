using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authService;

    public DashboardViewModel()
    {
        _authService = ServiceLocator.GetService<IAuthenticationService>();
    }

    public string Title => "Dashboard";
    public string WelcomeMessage => $"Welcome, {_authService.GetDisplayName()}!";
    public string UserRoles => $"Roles: {string.Join(", ", _authService.GetRoles())}";
    public string Description => "Pending documents will appear here";
}
