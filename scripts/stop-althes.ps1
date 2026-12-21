<#
.SYNOPSIS
    Stops running Althes M2 services (Althes.Web, Althes.Api, ComfyUI, and llama-server).

.DESCRIPTION
    Stops processes recorded in .althes-pids.json. Pass -IncludePorts to also stop any
    process currently listening on the configured Althes ports (5173, 5088, 8080, 8188).

.EXAMPLE
    .\scripts\stop-althes.ps1

.EXAMPLE
    .\scripts\stop-althes.ps1 -IncludePorts
#>
[CmdletBinding()]
param(
    [int[]]$Ports = @(5173, 5088, 8080, 8188),
    [switch]$IncludePorts
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$pidFile = Join-Path $repoRoot '.althes-pids.json'

function Stop-ProcessTree([int]$ProcessId, [string]$Label) {
    if ($ProcessId -le 0) { return }
    $proc = Get-Process -Id $ProcessId -ErrorAction SilentlyContinue
    if ($null -ne $proc) {
        Write-Host "[Althes] Stopping $Label (PID $ProcessId)..." -ForegroundColor Cyan
        & cmd.exe /c "taskkill /PID $ProcessId /T /F >nul 2>&1"
    }
}

$stoppedAny = $false

if (Test-Path $pidFile) {
    $data = Get-Content -Path $pidFile -Raw | ConvertFrom-Json
    if ($null -ne $data.webPid) { Stop-ProcessTree -ProcessId ([int]$data.webPid) -Label 'Althes.Web'; $stoppedAny = $true }
    if ($null -ne $data.apiPid) { Stop-ProcessTree -ProcessId ([int]$data.apiPid) -Label 'Althes.Api'; $stoppedAny = $true }
    if ($null -ne $data.comfyUiPid) { Stop-ProcessTree -ProcessId ([int]$data.comfyUiPid) -Label 'ComfyUI'; $stoppedAny = $true }
    if ($null -ne $data.llamaPid) { Stop-ProcessTree -ProcessId ([int]$data.llamaPid) -Label 'llama-server'; $stoppedAny = $true }
    Remove-Item -Path $pidFile -Force -ErrorAction SilentlyContinue
}

if ($IncludePorts) {
    foreach ($port in $Ports) {
        $conns = Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue
        foreach ($conn in $conns) {
            if ($conn.OwningProcess -gt 0) {
                Stop-ProcessTree -ProcessId ([int]$conn.OwningProcess) -Label "port $port"
                $stoppedAny = $true
            }
        }
    }
}

if ($stoppedAny) {
    Write-Host "[Althes] Services stopped." -ForegroundColor Green
}
else {
    Write-Host "[Althes] No tracked Althes services found running." -ForegroundColor Yellow
}
