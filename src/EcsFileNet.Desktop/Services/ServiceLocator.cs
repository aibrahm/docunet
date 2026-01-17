using System;
using Microsoft.Extensions.DependencyInjection;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Simple service locator for accessing DI services from ViewModels.
/// This is a pragmatic approach for Avalonia desktop apps where constructor injection
/// isn't easily available for ViewModels created by XAML.
/// </summary>
public static class ServiceLocator
{
    private static IServiceProvider? _serviceProvider;
    private static IServiceScopeFactory? _scopeFactory;

    /// <summary>
    /// Gets or sets the service provider. Set during application startup.
    /// </summary>
    public static IServiceProvider ServiceProvider
    {
        get => _serviceProvider ?? throw new InvalidOperationException(
            "ServiceProvider has not been initialized. Ensure App.axaml.cs calls ConfigureServices.");
        set
        {
            _serviceProvider = value;
            _scopeFactory = value.GetService<IServiceScopeFactory>();
        }
    }

    /// <summary>
    /// Gets a service of the specified type.
    /// Creates a scope for scoped services to work properly with DbContext.
    /// </summary>
    /// <typeparam name="T">The type of service to get.</typeparam>
    /// <returns>The service instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the service is not registered.</exception>
    public static T GetService<T>() where T : class
    {
        // Create a scope for scoped services (like DbContext-dependent services)
        if (_scopeFactory != null)
        {
            var scope = _scopeFactory.CreateScope();
            return scope.ServiceProvider.GetRequiredService<T>();
        }
        return ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// Gets a service of the specified type, or null if not registered.
    /// </summary>
    /// <typeparam name="T">The type of service to get.</typeparam>
    /// <returns>The service instance or null.</returns>
    public static T? GetServiceOrDefault<T>() where T : class
    {
        if (_scopeFactory != null)
        {
            var scope = _scopeFactory.CreateScope();
            return scope.ServiceProvider.GetService<T>();
        }
        return ServiceProvider.GetService<T>();
    }
}
