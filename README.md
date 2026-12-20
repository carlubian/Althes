# Althes

Interactive story engine powered by local AI models.

## Repository layout

- `Althes.slnx` — .NET 10 solution
- `src/Althes.Domain/` — Core entities, enums, repository contract, and M2 image path conventions
- `src/Althes.Persistence/` — SQLite + FTS5 persistence and embedded SQL migrations
- `src/Althes.Inference/` — Thin LLM provider abstraction (`llama.cpp` server / Ollama) and single-GPU `LocalInferenceCoordinator`
- `src/Althes.Memory/` — 10K-token memory selection, chapter extraction, and contradiction validation
- `src/Althes.Session/` — Narrative session engine, suggestions, periodic goal checks, and AI story goal generation
- `src/Althes.Api/` — ASP.NET Core (.NET 10) REST API (`/api/v1`) with SSE streaming play endpoints and strict spoiler isolation
- `src/Althes.Web/` — React 19 + TypeScript + Vite web frontend (Armali-inspired coastal light design system)
- `scripts/` — PowerShell scripts to launch/stop the full stack and back up/restore the SQLite database
- `src/Althes.Benchmarks/`, `src/Althes.MemoryHarness/`, `src/Althes.SessionHarness/` — CLI harnesses for Phases 0–2
- `tests/` — Unit and integration test suites (`Althes.Inference.Tests`, `Althes.Memory.Tests`, `Althes.Session.Tests`, `Althes.Api.Tests`)

## Quick start (full local stack)

Prerequisites on the development machine: `.NET 10 SDK`, `Node.js 24+`, `Python 3.14+`, `llama.cpp` (`D:\AI\llama.cpp\llama-server.exe`), and GGUF models in `D:\AI\models`.

### Option A: One-command launch script (recommended)

From `D:\Git\Althes`:

```powershell
# Start llama-server (Qwen4-35B-A3B-Uncensored @ 64K ctx), Althes.Api, and Althes.Web, then open the browser
.\scripts\start-althes.ps1 -OpenBrowser
```

Press `Ctrl+C` in the terminal to cleanly stop all three services.

Useful options:

```powershell
# Use a different model preset (qwen4 [default], gemma26b, gemma12b)
.\scripts\start-althes.ps1 -Model gemma26b -OpenBrowser
.\scripts\start-althes.ps1 -Model gemma12b -OpenBrowser

# Run in background (detached) and stop later
.\scripts\start-althes.ps1 -Detach -OpenBrowser
.\scripts\stop-althes.ps1

# Start API + Web only (offline Library/Story CRUD, or if llama-server is already running)
.\scripts\start-althes.ps1 -SkipLlm -OpenBrowser
```

Service URLs and logs:
- **Web app:** `http://127.0.0.1:5173`
- **Backend API health:** `http://127.0.0.1:5088/api/v1/health`
- **llama.cpp server:** `http://127.0.0.1:8080/health`
- **Logs:** `D:\Git\Althes\logs\` (`llama-server.*.log`, `althes-api.*.log`, `althes-web.*.log`)

### Option B: Manual startup (3 terminals)

1. **Terminal 1 — `llama.cpp` server (`http://127.0.0.1:8080`):**

```powershell
D:\AI\llama.cpp\llama-server.exe `
  -m D:\AI\models\Qwen4-35B-A3B-Uncensored-AD-Q4_K_M-00001-of-00002.gguf `
  -np 1 -c 65536 -fa on --cache-type-k q8_0 --cache-type-v q8_0 `
  --cpu-moe -ot per_layer_token_embd=CPU --host 127.0.0.1 --port 8080
```

> **Note:** `-np 1` is mandatory on a 10 GB VRAM GPU so `llama-server` allocates a single KV cache slot.

2. **Terminal 2 — ASP.NET Core API (`http://127.0.0.1:5088`):**

```powershell
dotnet run --project src/Althes.Api --launch-profile http
```

3. **Terminal 3 — Vite TypeScript frontend (`http://127.0.0.1:5173`):**

```powershell
cd src/Althes.Web
npm install
npm run dev
```

## SQLite backup and restore

All stories, characters, locations, transcripts, facts, and narrator goals are stored in `src/Althes.Api/data/althes.db` (SQLite WAL mode).

```powershell
# Online WAL-safe backup (safe while Althes.Api is running) -> backups/althes-YYYYMMDD-HHmmss.db
.\scripts\backup-db.ps1

# Restore from a backup (stop Althes first; saves an automatic pre-restore safety copy)
.\scripts\stop-althes.ps1
.\scripts\restore-db.ps1 -BackupPath .\backups\althes-YYYYMMDD-HHmmss.db
```

## Running tests

```powershell
dotnet test Althes.slnx
cd src/Althes.Web; npm run build
```
