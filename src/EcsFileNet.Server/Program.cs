using EcsFileNet.Server.Configuration;
using EcsFileNet.Server.Data;
using EcsFileNet.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Enable running as Windows service in production
if (OperatingSystem.IsWindows())
{
    builder.Host.UseWindowsService();
}

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EcsFileNet API",
        Version = "v1",
        Description = "Document management API for the Egyptian Commercial Service"
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ASP.NET Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password policy — relaxed for government office LAN
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;

    // Lockout
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;

    // User
    options.User.RequireUniqueEmail = false; // Email not used, username-only
})
.AddEntityFrameworkStores<EcsFileNetDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
    .AddPolicy("ClerkOrAdmin", policy => policy.RequireRole("Admin", "Clerk"));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/access-denied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8); // Full work day
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddHttpContextAccessor();

// Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR(options =>
{
    options.MaximumReceiveMessageSize = 1_048_576; // 1 MB
});

// Configure DbContext — SQLite only
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<EcsFileNetDbContext>(options =>
    options.UseSqlite(connectionString));

// Configure Storage options
builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));

// Configure Backup options (kept for later phases)
builder.Services.Configure<BackupOptions>(builder.Configuration.GetSection("Backup"));

// Register services
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISourceEntityService, SourceEntityService>();
builder.Services.AddScoped<IConfidentialityService, ConfidentialityService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddSingleton<IBarcodeService, BarcodeService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IDocumentLinkService, DocumentLinkService>();

// TODO: Phase 5 — Re-add IWorkflowService, IDeadlineService
// TODO: Phase 5 — Re-add ISearchService, IAnalyticsService
// TODO: Phase 7 — Re-add IOcrService, ITextExtractionService
// TODO: Phase 8 — Re-add IBackupService, IAuditService

var app = builder.Build();

// Auto-create/migrate database and seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EcsFileNetDbContext>();
    await db.Database.EnsureCreatedAsync();

    // Enable WAL mode for better concurrent read performance
    await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");

    // Schema patches — add columns that EnsureCreated won't add to existing tables
    var patches = new[]
    {
        "ALTER TABLE Topics ADD COLUMN CreatedBy TEXT;",
    };
    foreach (var patch in patches)
    {
        try { await db.Database.ExecuteSqlRawAsync(patch); }
        catch (Microsoft.Data.Sqlite.SqliteException) { /* column already exists, ignore */ }
    }

    // Backfill barcodes: migrate ECS-YYYY-NNNNNN → ECS-YYYYMMDD-NNNNNN using CreatedAt date
    var oldFormatDocs = await db.Documents
        .Where(d => d.Barcode.Length == 15) // "ECS-2026-000001" = 15 chars, new format = 19
        .ToListAsync();
    if (oldFormatDocs.Count > 0)
    {
        foreach (var doc in oldFormatDocs)
        {
            var dateStr = doc.CreatedAt.ToString("yyyyMMdd");
            var seq = doc.Barcode.Split('-').Last(); // "000001"
            doc.Barcode = $"ECS-{dateStr}-{seq}";
        }
        await db.SaveChangesAsync();
    }

    // Seed roles
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Admin", "Clerk" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Seed default admin user
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    if (await userManager.FindByNameAsync("admin") == null)
    {
        var admin = new ApplicationUser
        {
            UserName = "admin",
            DisplayName = "Administrator",
            IsActive = true
        };
        await userManager.CreateAsync(admin, "admin");
        await userManager.AddToRolesAsync(admin, new[] { "Admin", "Clerk" });
    }

    // Seed default clerk user
    if (await userManager.FindByNameAsync("clerk") == null)
    {
        var clerk = new ApplicationUser
        {
            UserName = "clerk",
            DisplayName = "Clerk User",
            IsActive = true
        };
        await userManager.CreateAsync(clerk, "clerk");
        await userManager.AddToRoleAsync(clerk, "Clerk");
    }

    // Seed default categories if empty
    if (!await db.Categories.AnyAsync())
    {
        db.Categories.AddRange(
            new EcsFileNet.Shared.Models.Category { Name = "General", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Correspondence", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Contracts", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Reports", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Invoices", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Legal", IsActive = true },
            new EcsFileNet.Shared.Models.Category { Name = "Other", IsActive = true }
        );
        await db.SaveChangesAsync();
    }
}

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<EcsFileNet.Server.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
