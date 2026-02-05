# Install EcsFileNet Server as Windows Service
# Run as Administrator

$serviceName = "EcsFileNetServer"
$displayName = "ECS FileNet Document Server"
$description = "Document management server for Egyptian Commercial Service"
$exePath = Join-Path $PSScriptRoot "EcsFileNet.Server.exe"

# Check if running as admin
if (-NOT ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Error "Please run as Administrator"
    exit 1
}

# Check if executable exists
if (-NOT (Test-Path $exePath)) {
    Write-Error "Executable not found at: $exePath"
    Write-Error "Please ensure EcsFileNet.Server.exe is in the same directory as this script."
    exit 1
}

# Stop and remove existing service if present
if (Get-Service -Name $serviceName -ErrorAction SilentlyContinue) {
    Write-Host "Stopping existing service..."
    Stop-Service -Name $serviceName -Force
    sc.exe delete $serviceName
    Start-Sleep -Seconds 2
}

# Create the service
Write-Host "Creating service '$serviceName'..."
New-Service -Name $serviceName `
    -BinaryPathName $exePath `
    -DisplayName $displayName `
    -Description $description `
    -StartupType Automatic

# Start the service
Write-Host "Starting service..."
Start-Service -Name $serviceName

# Verify
$service = Get-Service -Name $serviceName
if ($service.Status -eq "Running") {
    Write-Host "Service '$serviceName' installed and started successfully" -ForegroundColor Green
    Write-Host "Display Name: $displayName"
    Write-Host "Status: $($service.Status)"
} else {
    Write-Error "Service installed but failed to start. Check Windows Event Log for details."
    exit 1
}
