<#
.SYNOPSIS
    Creates a consistent, WAL-safe online backup of the Althes SQLite database.

.DESCRIPTION
    Uses SQLite's online backup API (via Python 3 sqlite3) so it is safe to run even while
    Althes.Api is active, then verifies the backup with PRAGMA integrity_check.

.EXAMPLE
    .\scripts\backup-db.ps1

.EXAMPLE
    .\scripts\backup-db.ps1 -OutputPath D:\Backups\althes-m1.db
#>
[CmdletBinding()]
param(
    [string]$DatabasePath = '',
    [string]$OutputPath = ''
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($DatabasePath)) {
    $DatabasePath = Join-Path $repoRoot 'src\Althes.Api\data\althes.db'
}

if (-not (Test-Path $DatabasePath)) {
    throw "SQLite database not found at '$DatabasePath'."
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $backupDir = Join-Path $repoRoot 'backups'
    if (-not (Test-Path $backupDir)) {
        New-Item -ItemType Directory -Path $backupDir | Out-Null
    }
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $OutputPath = Join-Path $backupDir "althes-$stamp.db"
}
else {
    $parent = Split-Path -Parent $OutputPath
    if (-not [string]::IsNullOrWhiteSpace($parent) -and -not (Test-Path $parent)) {
        New-Item -ItemType Directory -Path $parent | Out-Null
    }
}

$pyCode = @'
import sqlite3, sys
src_path, dst_path = sys.argv[1], sys.argv[2]
src = sqlite3.connect(src_path)
dst = sqlite3.connect(dst_path)
try:
    with dst:
        src.backup(dst)
    res = dst.execute("PRAGMA integrity_check;").fetchone()[0]
    if res != "ok":
        raise RuntimeError(f"Backup integrity_check failed: {res}")
    counts = {
        "stories": dst.execute("SELECT COUNT(*) FROM stories").fetchone()[0],
        "characters": dst.execute("SELECT COUNT(*) FROM characters").fetchone()[0],
        "locations": dst.execute("SELECT COUNT(*) FROM locations").fetchone()[0],
        "chapters": dst.execute("SELECT COUNT(*) FROM chapters").fetchone()[0],
        "turns": dst.execute("SELECT COUNT(*) FROM turns").fetchone()[0],
        "facts": dst.execute("SELECT COUNT(*) FROM facts").fetchone()[0],
    }
    print(f"OK | stories={counts['stories']} characters={counts['characters']} locations={counts['locations']} chapters={counts['chapters']} turns={counts['turns']} facts={counts['facts']}")
finally:
    dst.close()
    src.close()
'@

$result = $pyCode | & python - $DatabasePath $OutputPath
if ($LASTEXITCODE -ne 0) {
    throw "SQLite backup failed."
}

$sizeKb = [math]::Round((Get-Item $OutputPath).Length / 1KB, 1)
Write-Host "[Althes] Backup created: $OutputPath ($sizeKb KB)" -ForegroundColor Green
Write-Host "[Althes] Integrity check: $result" -ForegroundColor Cyan
