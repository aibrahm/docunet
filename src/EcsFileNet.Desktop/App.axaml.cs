using System;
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
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http;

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

        // Configure LiveCharts2 with SkiaSharp rendering
        LiveCharts.Configure(config =>
            config
                .AddSkiaSharp()
                .AddDefaultMappers()
        );

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit.
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();

            // Use the MainWindowViewModel from ServiceLocator so it can be accessed for navigation
            var mainVm = ServiceLocator.GetService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm,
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

        // Check if API mode is enabled (default: true when Api:BaseUrl is configured)
        var apiConfig = configuration.GetSection("Api");
        var useApiMode = !string.IsNullOrEmpty(apiConfig["BaseUrl"]);

        // Register logging
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // Register localization service early (Phase 15 - Bilingual UI)
        // This must be registered before other services that may depend on localized strings
        services.AddSingleton<ILocalizationService, LocalizationService>();

        if (useApiMode)
        {
            // === API MODE ===
            // Services communicate with the Server via HTTP API
            ConfigureApiModeServices(services, configuration);
        }
        else
        {
            // === DIRECT DB MODE ===
            // Services access the database directly
            ConfigureDirectDbModeServices(services, configuration);
        }

        // Build service provider and set in ServiceLocator
        var serviceProvider = services.BuildServiceProvider();
        ServiceLocator.ServiceProvider = serviceProvider;

        if (useApiMode)
        {
            // Auto-login for development mode
            System.Threading.Tasks.Task.Run(async () =>
            {
                var authService = serviceProvider.GetRequiredService<ApiAuthenticationService>();
                var success = await authService.TryAutoLoginAsync();
                if (!success)
                {
                    System.Diagnostics.Debug.WriteLine("Warning: Auto-login failed. API calls may fail without authentication.");
                }
            }).Wait();
        }
        else
        {
            // Seed categories on startup (only in direct DB mode)
            System.Threading.Tasks.Task.Run(async () =>
            {
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<EcsFileNetDbContext>();
                await CategorySeeder.SeedAsync(dbContext);
            }).Wait();
        }
    }

    /// <summary>
    /// Configures services for API mode where the desktop client communicates
    /// with the EcsFileNet.Server via HTTP API.
    /// </summary>
    private void ConfigureApiModeServices(IServiceCollection services, IConfiguration configuration)
    {
        // API Configuration
        services.Configure<ApiOptions>(configuration.GetSection("Api"));

        // HttpClient factory and ApiClient (singleton so all services share the same auth token)
        services.AddHttpClient();
        services.AddSingleton<ApiClient>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var options = sp.GetRequiredService<IOptions<ApiOptions>>();
            return new ApiClient(httpClientFactory.CreateClient(), options);
        });

        // Auth options for UI config
        services.Configure<AuthOptions>(configuration.GetSection("Auth"));

        // API-based authentication service (uses JWT)
        services.AddSingleton<ApiAuthenticationService>();
        services.AddSingleton<IAuthenticationService>(sp => sp.GetRequiredService<ApiAuthenticationService>());

        // API-based services (replace direct DB services)
        services.AddSingleton<ApiDocumentService>();
        services.AddSingleton<IDocumentService>(sp => sp.GetRequiredService<ApiDocumentService>());

        services.AddSingleton<ApiCategoryService>();
        services.AddSingleton<ICategoryService>(sp => sp.GetRequiredService<ApiCategoryService>());

        services.AddSingleton<ApiSearchService>();
        services.AddSingleton<ISearchService>(sp => sp.GetRequiredService<ApiSearchService>());

        services.AddSingleton<ApiDocumentLinkingService>();
        services.AddSingleton<IDocumentLinkingService>(sp => sp.GetRequiredService<ApiDocumentLinkingService>());

        // Source entity service for lookup dropdowns
        services.AddSingleton<ApiSourceEntityService>();
        services.AddSingleton<ISourceEntityService>(sp => sp.GetRequiredService<ApiSourceEntityService>());

        // File download service for versions and attachments
        services.AddSingleton<ApiFileService>();

        // Workflow service for workflow operations (Phase 9)
        services.AddSingleton<ApiWorkflowService>();
        services.AddSingleton<IWorkflowService>(sp => sp.GetRequiredService<ApiWorkflowService>());

        // Deadline service for dashboard alerts (Phase 9)
        services.AddSingleton<ApiDeadlineService>();
        services.AddSingleton<IDeadlineService>(sp => sp.GetRequiredService<ApiDeadlineService>());

        // Scanner service - platform aware (Phase 10)
        // Windows: TWAIN scanner integration
        // Other platforms: File picker fallback
        if (OperatingSystem.IsWindows())
        {
            services.AddSingleton<IScannerService, TwainScannerService>();
        }
        else
        {
            services.AddSingleton<IScannerService, FallbackScannerService>();
        }

        // Document rendering service (Phase 12)
        services.AddSingleton<IDocumentRenderService, DocumentRenderService>();

        // Annotation service (Phase 12)
        services.AddSingleton<ApiAnnotationService>();
        services.AddSingleton<IAnnotationService>(sp => sp.GetRequiredService<ApiAnnotationService>());

        // QR code service (Phase 12)
        services.AddSingleton<IQrCodeService, QrCodeService>();

        // Signature service for electronic signatures (Phase 13)
        services.AddSingleton<ApiSignatureService>();
        services.AddSingleton<ISignatureService>(sp => sp.GetRequiredService<ApiSignatureService>());

        // Analytics service for dashboard (Phase 14)
        services.AddSingleton<ApiAnalyticsService>();
        services.AddSingleton<IAnalyticsService>(sp => sp.GetRequiredService<ApiAnalyticsService>());

        // Archive service for document archiving (Phase 16)
        services.AddSingleton<ApiArchiveService>();
        services.AddSingleton<IArchiveService>(sp => sp.GetRequiredService<ApiArchiveService>());

        // MainWindowViewModel for navigation (Phase 12)
        services.AddSingleton<MainWindowViewModel>();

        // Note: OCR, text extraction, and keyword services are server-side in API mode
        // They are not needed in the desktop client
    }

    /// <summary>
    /// Configures services for direct database mode where the desktop client
    /// accesses the database directly (for development or standalone use).
    /// </summary>
    private void ConfigureDirectDbModeServices(IServiceCollection services, IConfiguration configuration)
    {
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

        // Scanner service - platform aware (Phase 10)
        // Windows: TWAIN scanner integration
        // Other platforms: File picker fallback
        if (OperatingSystem.IsWindows())
        {
            services.AddSingleton<IScannerService, TwainScannerService>();
        }
        else
        {
            services.AddSingleton<IScannerService, FallbackScannerService>();
        }

        // Document rendering service (Phase 12)
        services.AddSingleton<IDocumentRenderService, DocumentRenderService>();

        // QR code service (Phase 12)
        services.AddSingleton<IQrCodeService, QrCodeService>();

        // MainWindowViewModel for navigation (Phase 12)
        services.AddSingleton<MainWindowViewModel>();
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
