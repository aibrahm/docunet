# DOCUNET Deployment Guide

## Prerequisites
- .NET 9 SDK (download from https://dotnet.microsoft.com/download/dotnet/9.0)
- Windows 10/11 or Windows Server 2019+
- Network access on port 5050

## Quick Start (Development)

```bash
cd src/EcsFileNet.Server
dotnet run
```
Open http://localhost:5050 — Default credentials: admin/admin

## Production Deployment

### 1. Clone the repository
```bash
git clone https://github.com/YOUR_ORG/ecs-filenet.git
cd ecs-filenet
```

### 2. Publish
```bash
dotnet publish src/EcsFileNet.Server/EcsFileNet.Server.csproj -c Release -o ./publish
```

### 3. Copy to server
Copy the entire `publish` folder to the Windows server (e.g., `C:\DOCUNET\`)

### 4. Run
```bash
cd C:\DOCUNET
dotnet EcsFileNet.Server.dll
```
The app listens on http://0.0.0.0:5050 — accessible from any device on the LAN.

### 5. Auto-start as Windows Service (recommended)

Using NSSM (Non-Sucking Service Manager):
```powershell
# Download NSSM from https://nssm.cc/download
nssm install DOCUNET "C:\DOCUNET\dotnet.exe" "C:\DOCUNET\EcsFileNet.Server.dll"
nssm set DOCUNET AppDirectory "C:\DOCUNET"
nssm set DOCUNET Start SERVICE_AUTO_START
nssm start DOCUNET
```

Or using sc.exe:
```powershell
sc create DOCUNET binPath= "C:\DOCUNET\EcsFileNet.Server.exe" start= auto
sc start DOCUNET
```

### 6. Firewall
Open port 5050 in Windows Firewall:
```powershell
netsh advfirewall firewall add rule name="DOCUNET" dir=in action=allow protocol=tcp localport=5050
```

## Network Access
Other devices on the same WiFi/LAN connect via browser:
```
http://SERVER_IP:5050
```
Find the server IP: `ipconfig` → look for IPv4 Address under your WiFi adapter.

## Data Storage
- **Database**: `EcsFileNet.db` (SQLite, in the app directory)
- **Documents**: `storage/` folder (PDFs and uploads)
- **Backups**: `backups/` folder (auto-created, last 7 kept)

## Backup
The app automatically backs up the database on every startup.
For manual backup, copy these files:
- `EcsFileNet.db`
- `storage/` folder

## Default Users
| Username | Password | Role |
|----------|----------|------|
| admin | admin | Admin |
| clerk | clerk | Clerk |

**Change passwords immediately after first login!**

## Troubleshooting
- **Port in use**: `netstat -ano | findstr :5050` to find and kill the process
- **Database locked**: Stop the app, delete `.db-wal` and `.db-shm` files, restart
- **Can't connect from other devices**: Check firewall rule and that server IP is correct
