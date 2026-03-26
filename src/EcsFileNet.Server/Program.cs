using EcsFileNet.Server.Configuration;
using EcsFileNet.Server.Data;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.Models;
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
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IDocumentLinkService, DocumentLinkService>();
builder.Services.AddSingleton<IBarcodeService, BarcodeService>();

// TODO: Phase 5 — Re-add IWorkflowService, IDeadlineService
// TODO: Phase 5 — Re-add ISearchService, IAnalyticsService
// TODO: Phase 7 — Re-add IOcrService, ITextExtractionService
// TODO: Phase 8 — Re-add IBackupService, IAuditService

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50MB
});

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
        "ALTER TABLE Documents ADD COLUMN ActionTaken TEXT;",
        "ALTER TABLE Documents ADD COLUMN ActionTakenBy TEXT;",
        "ALTER TABLE Documents ADD COLUMN ActionTakenAt TEXT;",
        "ALTER TABLE Documents ADD COLUMN DeliveredTo TEXT;",
        "ALTER TABLE Documents ADD COLUMN DeliveredAt TEXT;",
        "ALTER TABLE Documents ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0;",
    };
    foreach (var patch in patches)
    {
        try { await db.Database.ExecuteSqlRawAsync(patch); }
        catch (Microsoft.Data.Sqlite.SqliteException) { /* column already exists, ignore */ }
    }

    // Backfill barcodes: migrate old formats → compact ECS.YYYYMMDD.NNNN
    var oldFormatDocs = await db.Documents
        .Where(d => !d.Barcode.Contains(".")) // old formats used dashes, new uses dots
        .ToListAsync();
    if (oldFormatDocs.Count > 0)
    {
        foreach (var doc in oldFormatDocs)
        {
            var dateStr = doc.CreatedAt.ToString("yyyyMMdd");
            var seqStr = doc.Barcode.Split('-').Last(); // "000001" or "000005"
            var seq = int.Parse(seqStr);
            doc.Barcode = $"ECS.{dateStr}.{seq:D4}";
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
            new Category { Name = "General", IsActive = true },
            new Category { Name = "Correspondence", IsActive = true },
            new Category { Name = "Contracts", IsActive = true },
            new Category { Name = "Reports", IsActive = true },
            new Category { Name = "Invoices", IsActive = true },
            new Category { Name = "Legal", IsActive = true },
            new Category { Name = "Other", IsActive = true }
        );
        await db.SaveChangesAsync();
    }

    // Seed source entities (organizations) if empty
    if (!await db.SourceEntities.AnyAsync())
    {
        db.SourceEntities.AddRange(
            new SourceEntity { Name = "Ministry of Trade & Industry", IsActive = true },
            new SourceEntity { Name = "Ministry of ICT", IsActive = true },
            new SourceEntity { Name = "Egyptian Embassy - Washington DC", IsActive = true },
            new SourceEntity { Name = "Cairo Chamber of Commerce", IsActive = true },
            new SourceEntity { Name = "Ministry of Foreign Affairs", IsActive = true },
            new SourceEntity { Name = "Egyptian Commercial Service - Berlin", IsActive = true },
            new SourceEntity { Name = "GAFI (General Authority for Investment)", IsActive = true },
            new SourceEntity { Name = "Central Bank of Egypt", IsActive = true }
        );
        await db.SaveChangesAsync();
    }

    // Seed demo documents, topics, links, timeline if DB is empty
    if (!await db.Documents.AnyAsync())
    {
        var categories = await db.Categories.ToListAsync();
        var orgs = await db.SourceEntities.ToListAsync();
        var correspondenceCat = categories.First(c => c.Name == "Correspondence");
        var contractsCat = categories.First(c => c.Name == "Contracts");
        var reportsCat = categories.First(c => c.Name == "Reports");
        var legalCat = categories.First(c => c.Name == "Legal");
        var invoicesCat = categories.First(c => c.Name == "Invoices");

        var motMinistry = orgs.First(o => o.Name.Contains("Trade"));
        var mictMinistry = orgs.First(o => o.Name.Contains("ICT"));
        var embassy = orgs.First(o => o.Name.Contains("Embassy"));
        var chamber = orgs.First(o => o.Name.Contains("Chamber"));
        var mfa = orgs.First(o => o.Name.Contains("Foreign"));
        var ecsGermany = orgs.First(o => o.Name.Contains("Berlin"));
        var gafi = orgs.First(o => o.Name.Contains("GAFI"));

        // Find a demo PDF to reuse for all documents
        var storagePath = Path.Combine(app.Environment.ContentRootPath, "storage", "Documents");
        Directory.CreateDirectory(storagePath);
        var demoPdfSource = Path.Combine(app.Environment.ContentRootPath, "storage", "ecs-demo-doc.pdf");
        if (!File.Exists(demoPdfSource)) demoPdfSource = null;

        var now = DateTime.UtcNow;

        // ── Topics ──
        var topicTrade = new Topic { Name = "Trade Cooperation with Germany", Description = "Bilateral trade agreements and commercial cooperation with German partners", CreatedAt = now.AddDays(-30), CreatedBy = "admin" };
        var topicICT = new Topic { Name = "Digital Transformation Initiative", Description = "ICT modernization and e-government projects", CreatedAt = now.AddDays(-25), CreatedBy = "admin" };
        var topicExpo = new Topic { Name = "Egypt Expo 2026 Preparations", Description = "Planning and logistics for the Egyptian trade exhibition", CreatedAt = now.AddDays(-20), CreatedBy = "admin" };
        var topicInvestment = new Topic { Name = "Foreign Investment Incentives", Description = "New investment law amendments and incentive packages", CreatedAt = now.AddDays(-15), CreatedBy = "admin" };
        var topicBudget = new Topic { Name = "Q1 2026 Budget Review", Description = "Quarterly budget analysis and expenditure report", CreatedAt = now.AddDays(-10), CreatedBy = "admin" };
        var topicLegal = new Topic { Name = "MOU Framework - Egypt–Japan", Description = "Memorandum of understanding for commercial exchange", CreatedAt = now.AddDays(-8), CreatedBy = "admin" };

        db.Topics.AddRange(topicTrade, topicICT, topicExpo, topicInvestment, topicBudget, topicLegal);
        await db.SaveChangesAsync();

        // Helper: create document + version + timeline
        async Task<Document> SeedDoc(Document doc, string timelineNote)
        {
            doc.Id = Guid.NewGuid();
            doc.ReceivedDate = doc.ReceivedDate == default ? now : doc.ReceivedDate;
            doc.CreatedAt = doc.ReceivedDate;
            doc.CreatedBy ??= "admin";
            doc.Barcode = $"ECS.{doc.CreatedAt:yyyyMMdd}.{doc.SequenceNumber:D4}";

            db.Documents.Add(doc);
            await db.SaveChangesAsync();

            // Copy demo PDF as version 1
            if (demoPdfSource != null)
            {
                var docDir = Path.Combine(storagePath, doc.Id.ToString());
                Directory.CreateDirectory(docDir);
                var destFile = Path.Combine(docDir, "1_document.pdf");
                File.Copy(demoPdfSource, destFile, true);

                db.Set<DocumentVersion>().Add(new DocumentVersion
                {
                    DocumentId = doc.Id,
                    VersionNumber = 1,
                    FileName = "document.pdf",
                    ContentType = "application/pdf",
                    FilePath = destFile,
                    FileSize = new FileInfo(destFile).Length,
                    CreatedAt = doc.CreatedAt,
                    CreatedBy = doc.CreatedBy
                });
            }

            db.TimelineEntries.Add(new TimelineEntry
            {
                DocumentId = doc.Id, EntryType = TimelineEntryType.Created,
                Content = timelineNote, CreatedAt = doc.CreatedAt, CreatedBy = doc.CreatedBy
            });
            await db.SaveChangesAsync();
            return doc;
        }

        // ── Document 1: Incoming — Trade cooperation letter ──
        var doc1 = await SeedDoc(new Document
        {
            SequenceNumber = 1, Subject = "Letter from Minister of Trade regarding bilateral cooperation",
            ReferenceNumber = "0001/2026/و", Direction = DocumentDirection.Incoming,
            Status = DocumentStatus.Registered, CategoryId = correspondenceCat.Id,
            SourceEntityId = motMinistry.Id, SenderName = "Mohamed Farid",
            Urgency = UrgencyLevel.Custom, CustomDays = 14, Confidentiality = ConfidentialityLevel.TopSecret,
            Deadline = now.AddDays(14), ReceivedDate = now.AddDays(-5), PrimaryTopicId = topicTrade.Id
        }, "Document registered — incoming correspondence from Ministry of Trade");

        // ── Document 2: Incoming — ICT modernization proposal ──
        var doc2 = await SeedDoc(new Document
        {
            SequenceNumber = 2, Subject = "ICT Infrastructure Modernization Proposal",
            ReferenceNumber = "0002/2026/و", Direction = DocumentDirection.Incoming,
            Status = DocumentStatus.Registered, CategoryId = reportsCat.Id,
            SourceEntityId = mictMinistry.Id, SenderName = "Ahmed Hassan",
            Urgency = UrgencyLevel.Urgent, Confidentiality = ConfidentialityLevel.Confidential,
            Deadline = now.AddDays(5), ReceivedDate = now.AddDays(-3), PrimaryTopicId = topicICT.Id
        }, "Document registered — ICT modernization proposal received");

        // ── Document 3: Outgoing — Expo invitation draft ──
        var doc3 = await SeedDoc(new Document
        {
            SequenceNumber = 3, Subject = "Invitation to Egypt Expo 2026 — Draft",
            ReferenceNumber = "0003/2026/ص", Direction = DocumentDirection.Outgoing,
            Status = DocumentStatus.Draft, CategoryId = correspondenceCat.Id,
            RecipientOrgId = ecsGermany.Id, RecipientPersonName = "Dr. Klaus Weber",
            PreparedByDepartment = "Commercial Affairs", Urgency = UrgencyLevel.Normal,
            Confidentiality = ConfidentialityLevel.Public,
            Deadline = now.AddDays(7), ReceivedDate = now.AddDays(-2), PrimaryTopicId = topicExpo.Id,
            CreatedBy = "clerk"
        }, "Outgoing draft created — expo invitation");

        // ── Document 4: Incoming — Investment law amendments ──
        var doc4 = await SeedDoc(new Document
        {
            SequenceNumber = 4, Subject = "New Investment Incentives — Law Amendment Notification",
            ReferenceNumber = "0004/2026/و", Direction = DocumentDirection.Incoming,
            Status = DocumentStatus.Registered, CategoryId = legalCat.Id,
            SourceEntityId = gafi.Id, SenderName = "Dr. Hossam Heiba",
            Urgency = UrgencyLevel.VeryUrgent, Confidentiality = ConfidentialityLevel.Secret,
            Deadline = now.AddDays(2), ReceivedDate = now.AddDays(-1), PrimaryTopicId = topicInvestment.Id
        }, "Document registered — urgent investment law notification from GAFI");

        // ── Document 5: Internal — Budget review memo ──
        var doc5 = await SeedDoc(new Document
        {
            SequenceNumber = 5, Subject = "Q1 2026 Budget Review — Internal Memo",
            ReferenceNumber = "0005/2026/د", Direction = DocumentDirection.Internal,
            Status = DocumentStatus.Registered, CategoryId = reportsCat.Id,
            Urgency = UrgencyLevel.Normal, Confidentiality = ConfidentialityLevel.Internal,
            Deadline = now.AddDays(14), ReceivedDate = now.AddDays(-7), PrimaryTopicId = topicBudget.Id
        }, "Internal memo registered — Q1 budget review");

        // ── Document 6: Outgoing — Reply to trade cooperation (response to doc1) ──
        var doc6 = await SeedDoc(new Document
        {
            SequenceNumber = 6, Subject = "Reply — Bilateral Trade Cooperation Agreement",
            ReferenceNumber = "0006/2026/ص", Direction = DocumentDirection.Outgoing,
            Status = DocumentStatus.Approved, CategoryId = correspondenceCat.Id,
            RecipientOrgId = motMinistry.Id, RecipientPersonName = "Mohamed Farid",
            PreparedByDepartment = "Commercial Affairs", ResponseToId = doc1.Id,
            Urgency = UrgencyLevel.Urgent, Confidentiality = ConfidentialityLevel.TopSecret,
            Deadline = now.AddDays(3), ReceivedDate = now.AddDays(-1), PrimaryTopicId = topicTrade.Id,
            CreatedBy = "clerk"
        }, "Outgoing reply drafted and approved — trade cooperation");

        // ── Document 7: Incoming — Embassy trade report ──
        var doc7 = await SeedDoc(new Document
        {
            SequenceNumber = 7, Subject = "Annual Trade Report — US Market Analysis 2025",
            ReferenceNumber = "0007/2026/و", Direction = DocumentDirection.Incoming,
            Status = DocumentStatus.Registered, CategoryId = reportsCat.Id,
            SourceEntityId = embassy.Id, SenderName = "Amb. Motaz Zahran",
            Urgency = UrgencyLevel.Normal, Confidentiality = ConfidentialityLevel.Confidential,
            Deadline = now.AddDays(21), ReceivedDate = now.AddDays(-10), PrimaryTopicId = topicTrade.Id
        }, "Document registered — annual US trade report from embassy");

        // ── Document 8: Incoming — MOU from Chamber ──
        var doc8 = await SeedDoc(new Document
        {
            SequenceNumber = 8, Subject = "MOU Draft — Cairo Chamber & Japan External Trade Org",
            ReferenceNumber = "0008/2026/و", Direction = DocumentDirection.Incoming,
            Status = DocumentStatus.Registered, CategoryId = contractsCat.Id,
            SourceEntityId = chamber.Id, SenderName = "Eng. Ibrahim Saad",
            Urgency = UrgencyLevel.Urgent, Confidentiality = ConfidentialityLevel.Confidential,
            Deadline = now.AddDays(5), ReceivedDate = now.AddDays(-4), PrimaryTopicId = topicLegal.Id
        }, "Document registered — MOU draft from Cairo Chamber of Commerce");

        // ── Document References (links) ──
        // doc6 references doc1 (reply to)
        db.DocumentReferences.Add(new DocumentReference { SourceDocumentId = doc6.Id, TargetDocumentId = doc1.Id });
        // doc7 references doc1 (related trade topic)
        db.DocumentReferences.Add(new DocumentReference { SourceDocumentId = doc7.Id, TargetDocumentId = doc1.Id });
        // doc2 references doc5 (ICT budget implications)
        db.DocumentReferences.Add(new DocumentReference { SourceDocumentId = doc2.Id, TargetDocumentId = doc5.Id });
        // doc4 references doc8 (investment relates to MOU)
        db.DocumentReferences.Add(new DocumentReference { SourceDocumentId = doc4.Id, TargetDocumentId = doc8.Id });

        // ── Additional Topic Tags (docs can have multiple topics) ──
        db.Set<DocumentTopicTag>().AddRange(
            new DocumentTopicTag { DocumentId = doc1.Id, TopicId = topicExpo.Id },
            new DocumentTopicTag { DocumentId = doc3.Id, TopicId = topicTrade.Id },
            new DocumentTopicTag { DocumentId = doc6.Id, TopicId = topicExpo.Id },
            new DocumentTopicTag { DocumentId = doc7.Id, TopicId = topicInvestment.Id },
            new DocumentTopicTag { DocumentId = doc5.Id, TopicId = topicICT.Id }
        );

        // ── Extra timeline entries for richer activity ──
        db.TimelineEntries.AddRange(
            new TimelineEntry { DocumentId = doc1.Id, EntryType = TimelineEntryType.BarcodeStamped, Content = "Barcode stamped on page 1 (v1)", CreatedAt = now.AddDays(-5).AddHours(1), CreatedBy = "clerk" },
            new TimelineEntry { DocumentId = doc1.Id, EntryType = TimelineEntryType.PagePrinted, Content = "Page 1 printed for admin signing", CreatedAt = now.AddDays(-5).AddHours(2), CreatedBy = "clerk" },
            new TimelineEntry { DocumentId = doc1.Id, EntryType = TimelineEntryType.FileScanUploaded, Content = "Signed page 1 re-scanned and uploaded (v2)", CreatedAt = now.AddDays(-4), CreatedBy = "clerk" },
            new TimelineEntry { DocumentId = doc1.Id, EntryType = TimelineEntryType.LinkedDocument, Content = $"Linked to reply: {doc6.ReferenceNumber}", CreatedAt = now.AddDays(-1), CreatedBy = "admin" },
            new TimelineEntry { DocumentId = doc2.Id, EntryType = TimelineEntryType.BarcodeStamped, Content = "Barcode stamped on page 1 (v1)", CreatedAt = now.AddDays(-3).AddHours(1), CreatedBy = "clerk" },
            new TimelineEntry { DocumentId = doc2.Id, EntryType = TimelineEntryType.ReminderSet, Content = "Reminder set: respond by deadline", CreatedAt = now.AddDays(-2), CreatedBy = "admin" },
            new TimelineEntry { DocumentId = doc4.Id, EntryType = TimelineEntryType.BarcodeStamped, Content = "Barcode stamped on page 1 (v1)", CreatedAt = now.AddDays(-1).AddHours(1), CreatedBy = "clerk" },
            new TimelineEntry { DocumentId = doc4.Id, EntryType = TimelineEntryType.MetadataEdited, Content = "Urgency changed to Very Urgent by admin", CreatedAt = now.AddDays(-1).AddHours(2), CreatedBy = "admin" },
            new TimelineEntry { DocumentId = doc6.Id, EntryType = TimelineEntryType.StatusChanged, Content = "Status changed: Draft → Approved", CreatedAt = now.AddDays(-1).AddHours(3), CreatedBy = "admin" },
            new TimelineEntry { DocumentId = doc8.Id, EntryType = TimelineEntryType.BarcodeStamped, Content = "Barcode stamped on page 1 (v1)", CreatedAt = now.AddDays(-4).AddHours(1), CreatedBy = "clerk" }
        );

        await db.SaveChangesAsync();
    }
}

// Backup SQLite database on startup
var dbPath = Path.Combine(app.Environment.ContentRootPath, "ecsfilenet.db");
var backupDir = Path.Combine(app.Environment.ContentRootPath, "backups");
Directory.CreateDirectory(backupDir);
var backupPath = Path.Combine(backupDir, $"EcsFileNet_{DateTime.Now:yyyyMMdd_HHmmss}.db");
if (File.Exists(dbPath))
{
    File.Copy(dbPath, backupPath, overwrite: true);
    // Keep only last 7 backups
    var oldBackups = Directory.GetFiles(backupDir, "EcsFileNet_*.db")
        .OrderByDescending(f => f)
        .Skip(7);
    foreach (var old in oldBackups)
        File.Delete(old);
    app.Logger.LogInformation("Database backed up to {Path}", backupPath);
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

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.Run();
