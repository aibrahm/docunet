# ECS FileNet Deployment Guide

## Overview

This guide covers deploying the ECS FileNet document management system to a Windows production environment.

**Components:**
- **Server**: ASP.NET Core Web API running as a Windows Service
- **Client**: Avalonia desktop application for Windows

## Prerequisites

### Server Requirements
- Windows Server 2019+ or Windows 10/11 Pro
- SQL Server 2019+ (local or networked)
- .NET 9.0 Runtime (included in self-contained deployment)
- Administrator access for service installation

### Client Requirements
- Windows 10/11
- Network access to server (port 5000 by default)

## Server Deployment

### 1. Publish the Server

From the solution root, run:

```powershell
dotnet publish src/EcsFileNet.Server -c Release -p:PublishProfile=WindowsService
```

This creates a self-contained executable in:
`src/EcsFileNet.Server/bin/publish/server/`

### 2. Prepare Deployment Folder

1. Create the installation directory:
   ```powershell
   New-Item -ItemType Directory -Path "C:\EcsFileNet\Server" -Force
   ```

2. Copy published files:
   ```powershell
   Copy-Item -Path "src\EcsFileNet.Server\bin\publish\server\*" -Destination "C:\EcsFileNet\Server\" -Recurse
   ```

3. Copy deployment scripts:
   ```powershell
   Copy-Item -Path "deployment\server\*.ps1" -Destination "C:\EcsFileNet\Server\"
   ```

### 3. Configure the Server

1. Copy production configuration:
   ```powershell
   Copy-Item -Path "deployment\server\appsettings.Production.json" -Destination "C:\EcsFileNet\Server\"
   ```

2. Edit `appsettings.Production.json`:

   - **ConnectionStrings:DefaultConnection**: Set your SQL Server connection string
   - **Storage:BasePath**: Set document storage path (ensure folder exists with write permissions)
   - **Jwt:Secret**: Generate a secure 256-bit key (32+ characters)
   - **Kestrel:Endpoints:Http:Url**: Set the listening address

   Example JWT Secret generation:
   ```powershell
   [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
   ```

### 4. Prepare Database

1. Create the database in SQL Server:
   ```sql
   CREATE DATABASE EcsFileNet;
   ```

2. The server will apply migrations automatically on first run, or run:
   ```powershell
   dotnet ef database update --project src/EcsFileNet.Server
   ```

### 5. Create Storage Directories

```powershell
New-Item -ItemType Directory -Path "D:\EcsFileNet\Storage" -Force
New-Item -ItemType Directory -Path "D:\EcsFileNet\Backups" -Force
```

Ensure the service account has write access to these directories.

### 6. Install as Windows Service

Run PowerShell as Administrator:

```powershell
cd C:\EcsFileNet\Server
.\install-service.ps1
```

### 7. Configure Firewall

Allow inbound traffic on port 5000:

```powershell
New-NetFirewallRule -DisplayName "ECS FileNet Server" -Direction Inbound -Protocol TCP -LocalPort 5000 -Action Allow
```

### 8. Verify Installation

- Check Windows Services: Look for "ECS FileNet Document Server"
- Test API: `http://localhost:5000/swagger`
- Check logs: Windows Event Viewer > Application

## Client Deployment

### 1. Publish the Client

```powershell
dotnet publish src/EcsFileNet.Desktop -c Release
```

Output in: `src/EcsFileNet.Desktop/bin/publish/client/`

### 2. Configure Client

1. Copy `deployment\client\appsettings.Production.json` to the client folder

2. Edit and set:
   - **ApiBaseUrl**: Server address (e.g., `http://192.168.1.100:5000`)
   - **Auth:UseDevAuth**: Set to `false` for production

### 3. Distribute

Copy the client folder to each workstation:
- `EcsFileNet.Desktop.exe` - Main executable
- `appsettings.Production.json` - Configuration (rename to `appsettings.json`)

## Service Management

### Start/Stop Service

```powershell
# Start
Start-Service -Name EcsFileNetServer

# Stop
Stop-Service -Name EcsFileNetServer

# Restart
Restart-Service -Name EcsFileNetServer

# Check status
Get-Service -Name EcsFileNetServer
```

### Uninstall Service

```powershell
cd C:\EcsFileNet\Server
.\uninstall-service.ps1
```

### View Logs

- Windows Event Viewer > Windows Logs > Application
- Filter by Source: "EcsFileNet.Server"

## Troubleshooting

### Service Won't Start

1. Check Event Viewer for error details
2. Verify `appsettings.Production.json` syntax (use JSON validator)
3. Ensure database connection string is correct
4. Verify storage paths exist and are writable
5. Test running manually: `.\EcsFileNet.Server.exe`

### Client Can't Connect

1. Verify server is running: `Get-Service EcsFileNetServer`
2. Test from server: `curl http://localhost:5000/api/health`
3. Check firewall rules on server
4. Verify client `ApiBaseUrl` matches server address
5. Test network connectivity: `Test-NetConnection -ComputerName SERVER_IP -Port 5000`

### Database Connection Issues

1. Verify SQL Server is running
2. Check connection string in `appsettings.Production.json`
3. Ensure SQL Server allows the service account access
4. For Integrated Security, the service runs as Local System by default

## Security Recommendations

1. **JWT Secret**: Use a cryptographically secure random key (32+ characters)
2. **HTTPS**: Consider using HTTPS with a valid certificate for production
3. **Firewall**: Only allow port 5000 from internal network
4. **SQL Server**: Use a dedicated service account with minimal permissions
5. **Backups**: Configure automated database and file backups

## Maintenance

### Updating the Server

1. Stop the service: `Stop-Service EcsFileNetServer`
2. Backup current installation
3. Copy new published files (preserve `appsettings.Production.json`)
4. Start the service: `Start-Service EcsFileNetServer`

### Database Backups

Configure SQL Server maintenance plans or use:
```sql
BACKUP DATABASE EcsFileNet TO DISK = 'D:\EcsFileNet\Backups\EcsFileNet.bak'
```

### File Storage Backups

Schedule robocopy or Windows Backup for `D:\EcsFileNet\Storage`
