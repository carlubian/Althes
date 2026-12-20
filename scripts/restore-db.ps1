<#
.SYNOPSIS
    Restores the Althes SQLite database from a verified backup file.

.DESCRIPTION
    Verifies the backup with PRAGMA integrity_check, checks that Althes.Api is not running on port 5088,
    saves a pre-restore safety copy of the current database, replaces the database cleanly (removing stale
    WAL/SHM files), and confirms integrity after restore.

.EXAMPLE
    .\scripts\restore-db.ps1 -BackupPath .\backups\althes-20261220-103000.db
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$BackupPath,

    [string]$DatabasePath = '',

    [int]$ApiPort = 5088,

    [switch]$Force
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($DatabasePath)) {
    $DatabasePath = Join-Path $repoRoot 'src\Althes.Api\data\althes.db'
}

if (-not (Test-Path $BackupPath)) {
    throw "Backup file not found at '$BackupPath'."
}

if (-not $Force) {
    $apiListening = Get-NetTCPConnection -LocalPort $ApiPort -State Listen -ErrorAction SilentlyContinue
    if ($null -ne $apiListening) {
        throw "Althes.Api appears to be running on port $ApiPort. Stop it first (.\scripts\stop-althes.ps1) before restoring, or pass -Force."
    }
}

$pyVerify = @'
import sqlite3, sys
conn = sqlite3.connect(sys.argv[1])
try:
    res = conn.execute("PRAGMA integrity_check;").fetchone()[0]
    if res != "ok":
        raise RuntimeError(f"Integrity check failed: {res}")
    stories = conn.execute("SELECT COUNT(*) FROM stories").fetchone()[0]
    chapters = conn.execute("SELECT COUNT(*) FROM chapters").fetchone()[0]
    turns = conn.execute("SELECT COUNT(*) FROM turns").fetchone()[0]
    facts = conn.execute("SELECT COUNT(*) FROM facts").fetchone()[0]
    print(f"OK | stories={stories} chapters={chapters} turns={turns} facts={facts}")
finally:
    conn.close()
'@

Write-Host "[Althes] Verifying backup '$BackupPath'..." -ForegroundColor Cyan
$verifyResult = $pyVerify | & python - $BackupPath
if ($LASTEXITCODE -ne 0) {
    throw "Backup verification failed. Restore aborted."
}
Write-Host "[Althes] Backup verified: $verifyResult" -ForegroundColor Green

$dbDir = Split-Path -Parent $DatabasePath
if (-not (Test-Path $dbDir)) {
    New-Item -ItemType Directory -Path $dbDir | Out-Null
}

if (Test-Path $DatabasePath) {
    $backupDir = Join-Path $repoRoot 'backups'
    if (-not (Test-Path $backupDir)) {
        New-Item -ItemType Directory -Path $backupDir | Out-Null
    }
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $safetyCopy = Join-Path $backupDir "pre-restore-$stamp.db"
    & (Join-Path $PSScriptRoot 'backup-db.ps1') -DatabasePath $DatabasePath -OutputPath $safetyCopy
}

# Remove stale WAL/SHM files before replacing
foreach ($suffix in @('-wal', '-shm')) {
    $sidecar = "$DatabasePath$suffix"
    if (Test-Path $sidecar) {
        Remove-Item -Path $sidecar -Force
    }
}

Copy-Item -Path $BackupPath -Destination $DatabasePath -Force

$postVerify = $pyVerify | & python - $DatabasePath
if ($LASTEXITCODE -ne 0) {
    throw "Post-restore integrity verification failed!"
}

Write-Host "[Althes] Database restored to '$DatabasePath'." -ForegroundColor Green
Write-Host "[Althes] Post-restore check: $postVerify" -ForegroundColor Cyan
