# Uninstall EcsFileNet Server Windows Service
# Run as Administrator

$serviceName = "EcsFileNetServer"

# Check if running as admin
if (-NOT ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Error "Please run as Administrator"
    exit 1
}

if (Get-Service -Name $serviceName -ErrorAction SilentlyContinue) {
    Write-Host "Stopping service '$serviceName'..."
    Stop-Service -Name $serviceName -Force -ErrorAction SilentlyContinue

    Write-Host "Removing service..."
    sc.exe delete $serviceName

    Start-Sleep -Seconds 2

    if (Get-Service -Name $serviceName -ErrorAction SilentlyContinue) {
        Write-Error "Failed to remove service. Please restart and try again."
        exit 1
    }

    Write-Host "Service '$serviceName' removed successfully" -ForegroundColor Green
} else {
    Write-Host "Service '$serviceName' not found" -ForegroundColor Yellow
}
