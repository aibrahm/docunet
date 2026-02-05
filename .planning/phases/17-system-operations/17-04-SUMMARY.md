# Plan 17-04 Summary: Deployment Packaging

## Objective
Create deployment packaging for server and desktop client, enabling production deployment of the server as a Windows service and client distribution.

## Completed Tasks

### Task 1: Configure server for Windows service deployment
- Added `Microsoft.Extensions.Hosting.WindowsServices` package (v8.0.1) to server project
- Added `RuntimeIdentifier: win-x64` for Windows-targeted builds
- Updated `Program.cs` with `UseWindowsService()` call for Windows service support
- Created publish profile at `Properties/PublishProfiles/WindowsService.pubxml` for self-contained deployment

**Files modified:**
- `src/EcsFileNet.Server/EcsFileNet.Server.csproj`
- `src/EcsFileNet.Server/Program.cs`
- `src/EcsFileNet.Server/Properties/PublishProfiles/WindowsService.pubxml` (new)

### Task 2: Create deployment scripts and configuration templates
- Created `deployment/` folder structure with server and client subdirectories
- Created PowerShell scripts for Windows service management:
  - `install-service.ps1`: Installs server as "EcsFileNetServer" Windows service with admin checks
  - `uninstall-service.ps1`: Safely removes the service
- Created production configuration templates:
  - `server/appsettings.Production.json`: SQL Server connection, storage paths, JWT config, Kestrel endpoints
  - `client/appsettings.Production.json`: API URL and auth settings
- Created comprehensive `deployment/README.md` with deployment instructions covering:
  - Prerequisites and requirements
  - Server deployment steps (publish, configure, database, install service)
  - Client deployment and distribution
  - Service management commands
  - Troubleshooting guide
  - Security recommendations

**Files created:**
- `deployment/server/install-service.ps1`
- `deployment/server/uninstall-service.ps1`
- `deployment/server/appsettings.Production.json`
- `deployment/client/appsettings.Production.json`
- `deployment/README.md`

### Task 3: Configure desktop client for deployment
- Added application metadata to csproj:
  - `ApplicationIcon`: Uses existing `avalonia-logo.ico`
  - `AssemblyTitle`: "ECS FileNet"
  - `Product`: "ECS FileNet Document Management"
  - `Company`: "Egyptian Commercial Service"
  - `Version`: "1.0.0"
- Added Release configuration for Windows deployment:
  - Self-contained single-file deployment
  - Compression enabled for smaller distribution size
- Created publish profile at `Properties/PublishProfiles/WindowsClient.pubxml`

**Files modified:**
- `src/EcsFileNet.Desktop/EcsFileNet.Desktop.csproj`
- `src/EcsFileNet.Desktop/Properties/PublishProfiles/WindowsClient.pubxml` (new)

## Verification Results
- [x] `dotnet build src/EcsFileNet.Server -c Release` succeeds (0 errors)
- [x] `dotnet build src/EcsFileNet.Desktop -c Release` succeeds (0 errors)
- [x] `deployment/` folder contains all configuration files
- [x] JSON configuration files validated for correct syntax
- [x] PowerShell scripts have valid syntax with admin checks

## Commits
1. `feat(17-04): configure server for Windows service deployment`
2. `feat(17-04): add deployment scripts and configuration templates`
3. `feat(17-04): configure desktop client for Windows deployment`

## Deployment Commands

**Publish server:**
```bash
dotnet publish src/EcsFileNet.Server -c Release -p:PublishProfile=WindowsService
```

**Publish client:**
```bash
dotnet publish src/EcsFileNet.Desktop -c Release -p:PublishProfile=WindowsClient
```

## Notes
- Server can run as both console application (development) and Windows service (production)
- Both projects configured for self-contained deployment (no .NET runtime required on target machines)
- Single-file deployment reduces distribution complexity
- Production configurations use placeholder values (SQL Server, JWT secret) that must be customized during deployment
