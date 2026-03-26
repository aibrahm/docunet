# DOCUNET Setup Script for Windows
# Run as Administrator

$installDir = "C:\DOCUNET"

Write-Host "=== DOCUNET Setup ===" -ForegroundColor Cyan

# Check .NET runtime
$dotnetVersion = dotnet --version 2>$null
if (-not $dotnetVersion) {
    Write-Host "ERROR: .NET SDK/Runtime not found. Install from https://dotnet.microsoft.com/download/dotnet/9.0" -ForegroundColor Red
    exit 1
}
Write-Host "Found .NET: $dotnetVersion" -ForegroundColor Green

# Create install directory
if (-not (Test-Path $installDir)) {
    New-Item -ItemType Directory -Path $installDir -Force | Out-Null
    Write-Host "Created $installDir"
}

# Build and publish
Write-Host "Building and publishing..." -ForegroundColor Yellow
dotnet publish src/EcsFileNet.Server/EcsFileNet.Server.csproj -c Release -o $installDir
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "Published to $installDir" -ForegroundColor Green

# Open firewall port
Write-Host "Opening firewall port 5050..." -ForegroundColor Yellow
netsh advfirewall firewall add rule name="DOCUNET" dir=in action=allow protocol=tcp localport=5050 2>$null

# Get server IP
$ip = (Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.InterfaceAlias -notmatch 'Loopback' -and $_.PrefixOrigin -eq 'Dhcp' } | Select-Object -First 1).IPAddress

Write-Host ""
Write-Host "=== Setup Complete ===" -ForegroundColor Green
Write-Host "To start: cd $installDir && dotnet EcsFileNet.Server.dll" -ForegroundColor White
Write-Host "Access at: http://${ip}:5050" -ForegroundColor Cyan
Write-Host "Default login: admin / admin" -ForegroundColor White
Write-Host ""
