# Plan 01-03 Summary: Server Cleanup & Blazor Shell

## Status: COMPLETE

## Tasks Completed

### Task 1: Update DbContext for new domain models and SQLite WAL
- Rewrote `EcsFileNetDbContext` with 10 DbSets matching new domain models
- Configured all relationships, composite PKs (DocumentTopicTag, TopicLink), unique indexes (ReferenceNumber, Barcode, Category.Name), and FK delete behaviors
- Document entity: 7 indexes, 5 FK relationships (Category=Restrict, SourceEntity=SetNull, RecipientOrg=SetNull, ResponseTo=Restrict, PrimaryTopic=SetNull)
- SQLite-only: removed dual-provider detection logic, hardcoded `datetime('now')` for defaults

### Task 2: Clean up Program.cs, csproj, and appsettings
- **Program.cs**: Stripped JWT auth, all deleted service registrations. Kept Blazor Server, SignalR, Swagger, CORS, DbContext, static files. Added WAL PRAGMA on startup. Added TODO comments for services to restore in later phases.
- **csproj**: Removed JwtBearer, SqlServer, Magick.NET, PdfPig, Blazor-ApexCharts. Kept SQLite, Swashbuckle, ZXing, EF Design, WindowsServices.
- **appsettings.json**: SQLite connection string, removed JWT and OCR sections, kept Storage and Backup sections.
- **Deleted 15 controllers**: Analytics, Annotations, Archive, Audit, Auth, Backup, Barcode, Deadline, Documents, Files, Links, OcrController, Search, Signatures, Workflow
- **Deleted 28 service files**: All services referencing deleted models (OCR, JWT, workflow, signatures, annotations, archive, backup, audit, barcode, linking, keywords, search, analytics, deadline, document)
- **Updated 4 service files**: ICategoryService, CategoryService, ISourceEntityService, SourceEntityService — simplified for new model shapes (removed NameEn, Code, DisplayOrder, CreatedAt, UpdatedAt references)
- **Kept 2 controllers**: CategoriesController, SourceEntitiesController (updated for new service signatures, removed [Authorize])
- **Deleted old SQL Server migrations** (using EnsureCreated for fresh schema)
- **Deleted arabic-stopwords.txt** embedded resource (no longer referenced)

### Task 3: Add bare Blazor Server layout shell
- **App.razor**: Root HTML document with Bootstrap 5, HeadOutlet + Routes with InteractiveServer render mode
- **Routes.razor**: Router with MainLayout as default, no auth (RouteView instead of AuthorizeRouteView)
- **_Imports.razor**: Cleaned up — removed ApexCharts, deleted component namespaces, auth references
- **MainLayout.razor**: Sidebar + main content flexbox layout
- **NavMenu.razor**: Dark sidebar with Home (/), Documents (/documents), Dashboard (/dashboard) NavLinks
- **Home.razor**: Landing page at "/" — displays category count from SQLite DB via injected DbContext

## Build Verification
- `dotnet build src/EcsFileNet.Server/EcsFileNet.Server.csproj` succeeds with 0 warnings, 0 errors

## Files Modified/Created
- `src/EcsFileNet.Server/Data/EcsFileNetDbContext.cs` — rewritten
- `src/EcsFileNet.Server/Program.cs` — rewritten
- `src/EcsFileNet.Server/appsettings.json` — updated
- `src/EcsFileNet.Server/EcsFileNet.Server.csproj` — updated
- `src/EcsFileNet.Server/Components/App.razor` — rewritten
- `src/EcsFileNet.Server/Components/Routes.razor` — rewritten
- `src/EcsFileNet.Server/Components/_Imports.razor` — rewritten
- `src/EcsFileNet.Server/Components/Layout/MainLayout.razor` — rewritten
- `src/EcsFileNet.Server/Components/Layout/NavMenu.razor` — rewritten
- `src/EcsFileNet.Server/Components/Pages/Home.razor` — created
- `src/EcsFileNet.Server/Services/CategoryService.cs` — updated
- `src/EcsFileNet.Server/Services/ICategoryService.cs` — updated
- `src/EcsFileNet.Server/Services/SourceEntityService.cs` — updated
- `src/EcsFileNet.Server/Services/ISourceEntityService.cs` — updated
- `src/EcsFileNet.Server/Controllers/CategoriesController.cs` — updated
- `src/EcsFileNet.Server/Controllers/SourceEntitiesController.cs` — updated

## Files Deleted
- 15 controllers, 28 service files, 9 migration files, OcrSettings.cs, arabic-stopwords.txt

## Commits
1. `refactor(01-03): update DbContext for new domain models and SQLite WAL`
2. `refactor(01-03): clean up Program.cs, csproj, and appsettings`
3. `feat(01-03): add bare Blazor Server layout shell`
