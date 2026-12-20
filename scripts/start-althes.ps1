<#
.SYNOPSIS
    Starts the complete Althes M1 local stack: llama.cpp server, ASP.NET Core API, and Vite React frontend.

.DESCRIPTION
    Launches llama-server (with the recommended RTX 3080 10 GB VRAM flags for the chosen model preset),
    Althes.Api (http://127.0.0.1:5088), and Althes.Web (http://127.0.0.1:5173).
    By default runs interactively and cleanly stops all launched services when you press Ctrl+C.
    Pass -Detach to leave services running in the background (stop them later with .\scripts\stop-althes.ps1).

.EXAMPLE
    .\scripts\start-althes.ps1 -OpenBrowser

.EXAMPLE
    .\scripts\start-althes.ps1 -Model gemma12b -OpenBrowser

.EXAMPLE
    .\scripts\start-althes.ps1 -SkipLlm
#>
[CmdletBinding()]
param(
    [ValidateSet('qwen4', 'gemma26b', 'gemma12b')]
    [string]$Model = 'qwen4',

    [int]$ContextSize = 0,

    [string]$LlamaDir = 'D:\AI\llama.cpp',

    [string]$ModelsDir = 'D:\AI\models',

    [int]$LlamaPort = 8080,

    [int]$ApiPort = 5088,

    [int]$WebPort = 5173,

    [switch]$SkipLlm,

    [switch]$OpenBrowser,

    [switch]$Detach
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$logsDir = Join-Path $repoRoot 'logs'
$pidFile = Join-Path $repoRoot '.althes-pids.json'
$apiProject = Join-Path $repoRoot 'src\Althes.Api\Althes.Api.csproj'
$webDir = Join-Path $repoRoot 'src\Althes.Web'

if (-not (Test-Path $logsDir)) {
    New-Item -ItemType Directory -Path $logsDir | Out-Null
}

function Write-Step([string]$Message) {
    Write-Host "[Althes] $Message" -ForegroundColor Cyan
}

function Write-Ok([string]$Message) {
    Write-Host "[Althes] $Message" -ForegroundColor Green
}

function Write-Warn([string]$Message) {
    Write-Host "[Althes] $Message" -ForegroundColor Yellow
}

function Test-PortListening([int]$Port) {
    $conn = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
    return ($null -ne $conn)
}

function Wait-HttpReady {
    param(
        [string]$Url,
        [int]$TimeoutSeconds,
        [string]$Name,
        [System.Diagnostics.Process]$Process = $null
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        if ($null -ne $Process -and $Process.HasExited) {
            throw "$Name exited prematurely with code $($Process.ExitCode). Check the logs in $logsDir."
        }
        try {
            $resp = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 3 -ErrorAction Stop
            if ($resp.StatusCode -ge 200 -and $resp.StatusCode -lt 500) {
                return $true
            }
        }
        catch {
            # Not ready yet
        }
        Start-Sleep -Milliseconds 1000
    }
    throw "Timed out waiting for $Name at $Url after ${TimeoutSeconds}s. Check the logs in $logsDir."
}

function Stop-ProcessTree([int]$ProcessId) {
    if ($ProcessId -le 0) { return }
    $proc = Get-Process -Id $ProcessId -ErrorAction SilentlyContinue
    if ($null -ne $proc) {
        & cmd.exe /c "taskkill /PID $ProcessId /T /F >nul 2>&1"
    }
}

# Resolve model preset
switch ($Model) {
    'qwen4' {
        $modelFile = Join-Path $ModelsDir 'Qwen4-35B-A3B-Uncensored-AD-Q4_K_M-00001-of-00002.gguf'
        $modelDisplayName = 'qwen4-35b-a3b-uncensored'
        $defaultCtx = 65536
        $extraLlamaArgs = @('--cpu-moe', '-ot', 'per_layer_token_embd=CPU')
    }
    'gemma26b' {
        $modelFile = Join-Path $ModelsDir 'gemma-4-26B-A4B-it-UD-Q4_K_M.gguf'
        $modelDisplayName = 'gemma-4-26b-a4b'
        $defaultCtx = 65536
        $extraLlamaArgs = @('--cpu-moe')
    }
    'gemma12b' {
        $modelFile = Join-Path $ModelsDir 'gemma-4-12b-it-Q4_K_M.gguf'
        $modelDisplayName = 'gemma-4-12b-it'
        $defaultCtx = 32768
        $extraLlamaArgs = @('-ngl', '99')
    }
}

$resolvedCtx = if ($ContextSize -gt 0) { $ContextSize } else { $defaultCtx }

$startedPids = @{
    startedAt = (Get-Date).ToString('o')
    model     = $modelDisplayName
    llamaPid  = $null
    apiPid    = $null
    webPid    = $null
}

$launchedProcesses = New-Object System.Collections.ArrayList

try {
    # 1. Start llama-server
    if ($SkipLlm) {
        Write-Warn "Skipping llama-server (-SkipLlm). Offline CRUD features will still work."
    }
    elseif (Test-PortListening -Port $LlamaPort) {
        Write-Warn "Port $LlamaPort is already in use; assuming llama-server is already running."
    }
    else {
        $llamaExe = Join-Path $LlamaDir 'llama-server.exe'
        if (-not (Test-Path $llamaExe)) {
            throw "llama-server.exe not found at '$llamaExe'. Pass -LlamaDir or install llama.cpp."
        }
        if (-not (Test-Path $modelFile)) {
            throw "Model file not found at '$modelFile'. Pass -ModelsDir or choose another -Model preset."
        }

        $llamaLogOut = Join-Path $logsDir 'llama-server.out.log'
        $llamaLogErr = Join-Path $logsDir 'llama-server.err.log'
        $llamaArgs = @(
            '-m', "`"$modelFile`"",
            '-np', '1',
            '-c', "$resolvedCtx",
            '-fa', 'on',
            '--cache-type-k', 'q8_0',
            '--cache-type-v', 'q8_0',
            '--host', '127.0.0.1',
            '--port', "$LlamaPort"
        ) + $extraLlamaArgs

        Write-Step "Starting llama-server ($modelDisplayName, ctx=$resolvedCtx) on http://127.0.0.1:$LlamaPort ..."
        $llamaProc = Start-Process -FilePath $llamaExe `
            -ArgumentList ($llamaArgs -join ' ') `
            -WorkingDirectory $LlamaDir `
            -RedirectStandardOutput $llamaLogOut `
            -RedirectStandardError $llamaLogErr `
            -WindowStyle Hidden `
            -PassThru

        [void]$launchedProcesses.Add($llamaProc)
        $startedPids.llamaPid = $llamaProc.Id

        [void](Wait-HttpReady -Url "http://127.0.0.1:$LlamaPort/health" -TimeoutSeconds 180 -Name 'llama-server' -Process $llamaProc)
        Write-Ok "llama-server is ready (PID $($llamaProc.Id))."
    }

    # 2. Start Althes.Api
    if (Test-PortListening -Port $ApiPort) {
        Write-Warn "Port $ApiPort is already in use; assuming Althes.Api is already running."
    }
    else {
        Write-Step "Building Althes.Api..."
        & dotnet build $apiProject --nologo -v minimal
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet build failed for Althes.Api."
        }

        $apiLogOut = Join-Path $logsDir 'althes-api.out.log'
        $apiLogErr = Join-Path $logsDir 'althes-api.err.log'

        $prevUrls = $env:ASPNETCORE_URLS
        $prevModel = $env:Althes__DefaultModel
        $prevBaseUrl = $env:Althes__LlmBaseUrl
        try {
            $env:ASPNETCORE_URLS = "http://127.0.0.1:$ApiPort"
            $env:Althes__DefaultModel = $modelDisplayName
            $env:Althes__LlmBaseUrl = "http://127.0.0.1:$LlamaPort"

            Write-Step "Starting Althes.Api on http://127.0.0.1:$ApiPort ..."
            $apiProc = Start-Process -FilePath 'dotnet' `
                -ArgumentList "run --no-build --project `"$apiProject`" --urls http://127.0.0.1:$ApiPort" `
                -WorkingDirectory $repoRoot `
                -RedirectStandardOutput $apiLogOut `
                -RedirectStandardError $apiLogErr `
                -WindowStyle Hidden `
                -PassThru
        }
        finally {
            $env:ASPNETCORE_URLS = $prevUrls
            $env:Althes__DefaultModel = $prevModel
            $env:Althes__LlmBaseUrl = $prevBaseUrl
        }

        [void]$launchedProcesses.Add($apiProc)
        $startedPids.apiPid = $apiProc.Id

        [void](Wait-HttpReady -Url "http://127.0.0.1:$ApiPort/api/v1/health" -TimeoutSeconds 60 -Name 'Althes.Api' -Process $apiProc)
        Write-Ok "Althes.Api is ready (PID $($apiProc.Id))."
    }

    # 3. Start Althes.Web (Vite dev server)
    if (Test-PortListening -Port $WebPort) {
        Write-Warn "Port $WebPort is already in use; assuming Althes.Web is already running."
    }
    else {
        $nodeModules = Join-Path $webDir 'node_modules'
        if (-not (Test-Path $nodeModules)) {
            Write-Step "Installing frontend dependencies (npm install)..."
            Push-Location $webDir
            try {
                & npm install
                if ($LASTEXITCODE -ne 0) {
                    throw "npm install failed in $webDir."
                }
            }
            finally {
                Pop-Location
            }
        }

        $webLogOut = Join-Path $logsDir 'althes-web.out.log'
        $webLogErr = Join-Path $logsDir 'althes-web.err.log'

        Write-Step "Starting Althes.Web (Vite) on http://127.0.0.1:$WebPort ..."
        $webProc = Start-Process -FilePath 'cmd.exe' `
            -ArgumentList "/c npm run dev -- --host 127.0.0.1 --port $WebPort" `
            -WorkingDirectory $webDir `
            -RedirectStandardOutput $webLogOut `
            -RedirectStandardError $webLogErr `
            -WindowStyle Hidden `
            -PassThru

        [void]$launchedProcesses.Add($webProc)
        $startedPids.webPid = $webProc.Id

        [void](Wait-HttpReady -Url "http://127.0.0.1:$WebPort" -TimeoutSeconds 60 -Name 'Althes.Web' -Process $webProc)
        Write-Ok "Althes.Web is ready (PID $($webProc.Id))."
    }

    # Persist PIDs for stop-althes.ps1
    $startedPids | ConvertTo-Json | Set-Content -Path $pidFile -Encoding UTF8

    # Check integrated health
    $health = Invoke-RestMethod -Uri "http://127.0.0.1:$ApiPort/api/v1/health" -TimeoutSec 5

    Write-Host ""
    Write-Host "==========================================================" -ForegroundColor DarkCyan
    Write-Host "  Althes M1 is running" -ForegroundColor Green
    Write-Host "  Frontend : http://127.0.0.1:$WebPort" -ForegroundColor White
    Write-Host "  API      : http://127.0.0.1:$ApiPort/api/v1/health" -ForegroundColor White
    Write-Host "  LLM      : http://127.0.0.1:$LlamaPort (reachable=$($health.llmReachable), model=$($health.defaultModel))" -ForegroundColor White
    Write-Host "  SQLite   : $($health.databaseStatus) ($($health.storyCount) stories, $($health.characterCount) characters, $($health.locationCount) locations)" -ForegroundColor White
    Write-Host "  Logs     : $logsDir" -ForegroundColor Gray
    Write-Host "==========================================================" -ForegroundColor DarkCyan
    Write-Host ""

    if ($OpenBrowser) {
        Start-Process "http://127.0.0.1:$WebPort"
    }

    if ($Detach) {
        Write-Ok "Running in detached mode. Stop all services with: .\scripts\stop-althes.ps1"
        return
    }

    Write-Host "Press Ctrl+C to stop all services started by this script..." -ForegroundColor Yellow
    while ($true) {
        Start-Sleep -Seconds 2
        foreach ($p in $launchedProcesses) {
            if ($p.HasExited) {
                Write-Warn "A child service (PID $($p.Id)) exited with code $($p.ExitCode). Check logs in $logsDir."
                return
            }
        }
    }
}
finally {
    if (-not $Detach -and $launchedProcesses.Count -gt 0) {
        Write-Host ""
        Write-Step "Stopping services started by this session..."
        for ($i = $launchedProcesses.Count - 1; $i -ge 0; $i--) {
            Stop-ProcessTree -ProcessId $launchedProcesses[$i].Id
        }
        if (Test-Path $pidFile) {
            Remove-Item $pidFile -Force -ErrorAction SilentlyContinue
        }
        Write-Ok "All services stopped."
    }
}
