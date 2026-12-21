<#
.SYNOPSIS
    Starts the complete Althes M2 local stack: llama.cpp router server, ComfyUI, ASP.NET Core API, and Vite React frontend.

.DESCRIPTION
    Launches llama-server in router mode (--models-preset, --models-max 1, --slot-save-path) for M2 single-GPU
    text/image switching with KV cache preservation, detects or launches local ComfyUI (http://127.0.0.1:8188),
    starts Althes.Api (http://127.0.0.1:5088), and starts Althes.Web (http://127.0.0.1:5173).
    By default runs interactively and cleanly stops all launched services when you press Ctrl+C.
    Pass -Detach to leave services running in the background (stop them later with .\scripts\stop-althes.ps1).

.EXAMPLE
    .\scripts\start-althes.ps1 -OpenBrowser

.EXAMPLE
    .\scripts\start-althes.ps1 -Model gemma12b -OpenBrowser

.EXAMPLE
    .\scripts\start-althes.ps1 -SkipComfyUi

.EXAMPLE
    .\scripts\start-althes.ps1 -SkipLlm -SkipComfyUi
#>
[CmdletBinding()]
param(
    [ValidateSet('qwen4', 'gemma26b', 'gemma12b')]
    [string]$Model = 'qwen4',

    [int]$ContextSize = 0,

    [string]$LlamaDir = 'D:\AI\llama.cpp',

    [string]$ModelsDir = 'D:\AI\models',

    [int]$LlamaPort = 8080,

    [string]$ComfyUiDir = 'D:\Comfy-Desktop\ComfyUI-Installs\Local\ComfyUI',

    [string]$ComfyUiDataDir = 'C:\ComfyUI_Data',

    [string]$ComfyUiSharedDir = 'D:\Comfy-Desktop\ComfyUI-Shared',

    [int]$ComfyUiPort = 8188,

    [int]$ApiPort = 5088,

    [int]$WebPort = 5173,

    [switch]$SkipLlm,

    [switch]$SkipComfyUi,

    [switch]$OpenBrowser,

    [switch]$Detach
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$logsDir = Join-Path $repoRoot 'logs'
$kvCacheDir = Join-Path $repoRoot 'src\Althes.Api\data\kv-cache'
$pidFile = Join-Path $repoRoot '.althes-pids.json'
$apiProject = Join-Path $repoRoot 'src\Althes.Api\Althes.Api.csproj'
$webDir = Join-Path $repoRoot 'src\Althes.Web'

foreach ($dir in @($logsDir, $kvCacheDir)) {
    if (-not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }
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

function Wait-LlamaModelLoaded {
    param(
        [string]$BaseUrl,
        [string]$ModelId,
        [int]$TimeoutSeconds,
        [System.Diagnostics.Process]$Process = $null
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        if ($null -ne $Process -and $Process.HasExited) {
            throw "llama-server exited prematurely with code $($Process.ExitCode). Check the logs in $logsDir."
        }
        try {
            $models = Invoke-RestMethod -Uri "$BaseUrl/models" -TimeoutSec 5 -ErrorAction Stop
            $entry = $models.data | Where-Object { $_.id -eq $ModelId } | Select-Object -First 1
            if ($null -ne $entry -and $entry.status.value -eq 'loaded') {
                return $true
            }
        }
        catch {
            # Retry
        }
        Start-Sleep -Milliseconds 1000
    }
    throw "Timed out waiting for llama-server model '$ModelId' to finish loading after ${TimeoutSeconds}s."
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
    }
    'gemma26b' {
        $modelFile = Join-Path $ModelsDir 'gemma-4-26B-A4B-it-UD-Q4_K_M.gguf'
        $modelDisplayName = 'gemma-4-26b-a4b'
        $defaultCtx = 65536
    }
    'gemma12b' {
        $modelFile = Join-Path $ModelsDir 'gemma-4-12b-it-Q4_K_M.gguf'
        $modelDisplayName = 'gemma-4-12b-it'
        $defaultCtx = 32768
    }
}

$resolvedCtx = if ($ContextSize -gt 0) { $ContextSize } else { $defaultCtx }

$startedPids = @{
    startedAt  = (Get-Date).ToString('o')
    model      = $modelDisplayName
    llamaPid   = $null
    comfyUiPid = $null
    apiPid     = $null
    webPid     = $null
}

$launchedProcesses = New-Object System.Collections.ArrayList

try {
    # 1. Start llama-server in router mode (--models-preset, --models-max 1, slot-save-path)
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

        $qwenFile = Join-Path $ModelsDir 'Qwen4-35B-A3B-Uncensored-AD-Q4_K_M-00001-of-00002.gguf'
        $gemma26File = Join-Path $ModelsDir 'gemma-4-26B-A4B-it-UD-Q4_K_M.gguf'
        $gemma12File = Join-Path $ModelsDir 'gemma-4-12b-it-Q4_K_M.gguf'

        $presetLines = @(
            '[*]'
            'np = 1'
            'fa = on'
            'cache-type-k = q8_0'
            'cache-type-v = q8_0'
            "slot-save-path = $kvCacheDir"
            ''
        )

        if (Test-Path $qwenFile) {
            $qwenCtx = if ($Model -eq 'qwen4') { $resolvedCtx } else { 65536 }
            $presetLines += @(
                '[qwen4-35b-a3b-uncensored]'
                "model = $qwenFile"
                "ctx-size = $qwenCtx"
                'cpu-moe = true'
                'override-tensor = per_layer_token_embd=CPU'
                ''
            )
        }
        if (Test-Path $gemma26File) {
            $g26Ctx = if ($Model -eq 'gemma26b') { $resolvedCtx } else { 65536 }
            $presetLines += @(
                '[gemma-4-26b-a4b]'
                "model = $gemma26File"
                "ctx-size = $g26Ctx"
                'cpu-moe = true'
                ''
            )
        }
        if (Test-Path $gemma12File) {
            $g12Ctx = if ($Model -eq 'gemma12b') { $resolvedCtx } else { 32768 }
            $presetLines += @(
                '[gemma-4-12b-it]'
                "model = $gemma12File"
                "ctx-size = $g12Ctx"
                'n-gpu-layers = 99'
                ''
            )
        }

        $presetFile = Join-Path $logsDir 'llama-presets.ini'
        [System.IO.File]::WriteAllText($presetFile, ($presetLines -join "`r`n"), [System.Text.UTF8Encoding]::new($false))

        $llamaLogOut = Join-Path $logsDir 'llama-server.out.log'
        $llamaLogErr = Join-Path $logsDir 'llama-server.err.log'
        $llamaArgs = @(
            '--models-preset', "`"$presetFile`"",
            '--models-max', '1',
            '--host', '127.0.0.1',
            '--port', "$LlamaPort"
        )

        Write-Step "Starting llama-server in router mode ($modelDisplayName, ctx=$resolvedCtx) on http://127.0.0.1:$LlamaPort ..."
        $llamaProc = Start-Process -FilePath $llamaExe `
            -ArgumentList ($llamaArgs -join ' ') `
            -WorkingDirectory $LlamaDir `
            -RedirectStandardOutput $llamaLogOut `
            -RedirectStandardError $llamaLogErr `
            -WindowStyle Hidden `
            -PassThru

        [void]$launchedProcesses.Add($llamaProc)
        $startedPids.llamaPid = $llamaProc.Id

        [void](Wait-HttpReady -Url "http://127.0.0.1:$LlamaPort/models" -TimeoutSeconds 60 -Name 'llama-server' -Process $llamaProc)
        Write-Step "Loading default text model '$modelDisplayName'..."
        $loadBody = @{ model = $modelDisplayName } | ConvertTo-Json -Compress
        try {
            Invoke-RestMethod -Uri "http://127.0.0.1:$LlamaPort/models/load" -Method Post -ContentType 'application/json' -Body $loadBody -TimeoutSec 30 | Out-Null
        }
        catch {
            Write-Warn "Initial /models/load call returned an error (continuing to poll /models): $($_.Exception.Message)"
        }
        [void](Wait-LlamaModelLoaded -BaseUrl "http://127.0.0.1:$LlamaPort" -ModelId $modelDisplayName -TimeoutSeconds 240 -Process $llamaProc)
        Write-Ok "llama-server router is ready with '$modelDisplayName' loaded (PID $($llamaProc.Id))."
    }

    # 2. Detect or start ComfyUI (M2 image backend)
    if ($SkipComfyUi) {
        Write-Warn "Skipping ComfyUI (-SkipComfyUi). Text narration and CRUD will still work."
    }
    elseif (Test-PortListening -Port $ComfyUiPort) {
        Write-Ok "ComfyUI detected on http://127.0.0.1:$ComfyUiPort (already running)."
    }
    else {
        $comfyPython = Join-Path $ComfyUiDir '.venv\Scripts\python.exe'
        $comfyMain = Join-Path $ComfyUiDir 'main.py'
        if (-not (Test-Path $comfyPython) -or -not (Test-Path $comfyMain)) {
            Write-Warn "ComfyUI not found at '$ComfyUiDir'. Starting without image generation (pass -ComfyUiDir or start ComfyUI manually)."
        }
        else {
            $comfyArgs = @(
                "`"$comfyMain`"",
                '--listen', '127.0.0.1',
                '--port', "$ComfyUiPort"
            )

            $extraYamlLines = @()
            if (Test-Path (Join-Path $ComfyUiSharedDir 'models')) {
                $sharedBase = $ComfyUiSharedDir.Replace('\', '/')
                $extraYamlLines += @(
                    'comfy_shared:'
                    "    base_path: $sharedBase"
                    '    checkpoints: models/checkpoints/'
                    '    clip: models/clip/'
                    '    text_encoders: models/text_encoders/'
                    '    diffusion_models: models/diffusion_models/'
                    '    unet: models/unet/'
                    '    loras: models/loras/'
                    '    vae: models/vae/'
                )
            }
            if (Test-Path (Join-Path $ComfyUiDataDir 'models')) {
                $dataBase = $ComfyUiDataDir.Replace('\', '/')
                $extraYamlLines += @(
                    'comfy_data:'
                    "    base_path: $dataBase"
                    '    checkpoints: models/checkpoints/'
                    '    clip: models/clip/'
                    '    text_encoders: models/text_encoders/'
                    '    diffusion_models: models/diffusion_models/'
                    '    unet: models/unet/'
                    '    loras: models/loras/'
                    '    vae: models/vae/'
                )
            }
            if ($extraYamlLines.Count -gt 0) {
                $extraYamlPath = Join-Path $logsDir 'comfyui-extra-model-paths.yaml'
                [System.IO.File]::WriteAllText($extraYamlPath, ($extraYamlLines -join "`r`n"), [System.Text.UTF8Encoding]::new($false))
                $comfyArgs += @('--extra-model-paths-config', "`"$extraYamlPath`"")
            }

            if (Test-Path (Join-Path $ComfyUiDataDir 'input')) {
                $comfyArgs += @('--input-directory', "`"$(Join-Path $ComfyUiDataDir 'input')`"")
            }
            if (Test-Path (Join-Path $ComfyUiDataDir 'output')) {
                $comfyArgs += @('--output-directory', "`"$(Join-Path $ComfyUiDataDir 'output')`"")
            }

            $comfyLogOut = Join-Path $logsDir 'comfyui.out.log'
            $comfyLogErr = Join-Path $logsDir 'comfyui.err.log'

            Write-Step "Starting ComfyUI on http://127.0.0.1:$ComfyUiPort ..."
            $comfyProc = Start-Process -FilePath $comfyPython `
                -ArgumentList ($comfyArgs -join ' ') `
                -WorkingDirectory $ComfyUiDir `
                -RedirectStandardOutput $comfyLogOut `
                -RedirectStandardError $comfyLogErr `
                -WindowStyle Hidden `
                -PassThru

            [void]$launchedProcesses.Add($comfyProc)
            $startedPids.comfyUiPid = $comfyProc.Id

            [void](Wait-HttpReady -Url "http://127.0.0.1:$ComfyUiPort/system_stats" -TimeoutSeconds 120 -Name 'ComfyUI' -Process $comfyProc)
            Write-Ok "ComfyUI is ready (PID $($comfyProc.Id))."
        }
    }

    # 3. Start Althes.Api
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
        $prevComfyUrl = $env:Althes__ComfyUiBaseUrl
        try {
            $env:ASPNETCORE_URLS = "http://127.0.0.1:$ApiPort"
            $env:Althes__DefaultModel = $modelDisplayName
            $env:Althes__LlmBaseUrl = "http://127.0.0.1:$LlamaPort"
            $env:Althes__ComfyUiBaseUrl = "http://127.0.0.1:$ComfyUiPort"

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
            $env:Althes__ComfyUiBaseUrl = $prevComfyUrl
        }

        [void]$launchedProcesses.Add($apiProc)
        $startedPids.apiPid = $apiProc.Id

        [void](Wait-HttpReady -Url "http://127.0.0.1:$ApiPort/api/v1/health" -TimeoutSeconds 60 -Name 'Althes.Api' -Process $apiProc)
        Write-Ok "Althes.Api is ready (PID $($apiProc.Id))."
    }

    # 4. Start Althes.Web (Vite dev server)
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
    Write-Host "  Althes M2 is running" -ForegroundColor Green
    Write-Host "  Frontend : http://127.0.0.1:$WebPort" -ForegroundColor White
    Write-Host "  API      : http://127.0.0.1:$ApiPort/api/v1/health" -ForegroundColor White
    Write-Host "  LLM      : http://127.0.0.1:$LlamaPort (router, reachable=$($health.llmReachable), model=$($health.defaultModel))" -ForegroundColor White
    Write-Host "  ComfyUI  : http://127.0.0.1:$ComfyUiPort (reachable=$($health.comfyUiReachable))" -ForegroundColor White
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
