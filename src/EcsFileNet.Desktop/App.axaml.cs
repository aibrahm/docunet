using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using EcsFileNet.Desktop.Configuration;
using EcsFileNet.Desktop.Data;
using EcsFileNet.Desktop.Services;
using EcsFileNet.Desktop.ViewModels;
using EcsFileNet.Desktop.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EcsFileNet.Desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Configure services
        ConfigureServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit.
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices()
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        // Create service collection
        var services = new ServiceCollection();

        // Register configuration
        services.AddSingleton<IConfiguration>(configuration);

        // Register DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddDbContext<EcsFileNetDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        // Register storage options and service
        services.Configure<StorageOptions>(configuration.GetSection("Storage"));
        services.AddSingleton<IFileStorageService, FileStorageService>();

        // Register auth options
        services.Configure<AuthOptions>(configuration.GetSection("Auth"));

        // Register auth service based on platform and config
        var authConfig = configuration.GetSection("Auth");
        var useDevAuth = authConfig.GetValue<bool>("UseDevAuth");

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && !useDevAuth)
        {
            services.AddSingleton<IAuthenticationService, WindowsAuthenticationService>();
        }
        else
        {
            services.AddSingleton<IAuthenticationService, DevAuthenticationService>();
        }

        // Register document service (scoped because it depends on scoped DbContext)
        services.AddScoped<IDocumentService, DocumentService>();

        // Register category service (scoped because it depends on scoped DbContext)
        services.AddScoped<ICategoryService, CategoryService>();

        // Register logging
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // Register OCR options and service
        services.Configure<OcrSettings>(configuration.GetSection("Ocr"));
        services.AddSingleton<IOcrService, OcrService>();

        // Register text extraction service (scoped for database access)
        services.AddScoped<ITextExtractionService, TextExtractionService>();

        // Register document text extractor for background extraction
        services.AddScoped<DocumentTextExtractor>();

        // Register search service for full-text search (scoped for database access)
        services.AddScoped<ISearchService, SearchService>();

        // Register keyword extraction service (singleton - stateless, stop words loaded once)
        services.AddSingleton<IKeywordExtractionService, KeywordExtractionService>();

        // Register document linking service (scoped - uses DbContext)
        services.AddScoped<IDocumentLinkingService, DocumentLinkingService>();

        // Build service provider and set in ServiceLocator
        var serviceProvider = services.BuildServiceProvider();
        ServiceLocator.ServiceProvider = serviceProvider;

        // Seed categories on startup
        System.Threading.Tasks.Task.Run(async () =>
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EcsFileNetDbContext>();
            await CategorySeeder.SeedAsync(dbContext);
        }).Wait();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}