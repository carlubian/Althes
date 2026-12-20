# Althes

Interactive story engine powered by local AI models.

## Repository layout

- `Althes.slnx` — .NET 10 solution
- `src/Althes.Domain/` — Core entities, enums, repository contract, and M2 image path conventions
- `src/Althes.Persistence/` — SQLite + FTS5 persistence and embedded SQL migrations
- `src/Althes.Inference/` — Thin LLM provider abstraction (`llama.cpp` server / Ollama) and single-GPU `LocalInferenceCoordinator`
- `src/Althes.Memory/` — 10K-token memory selection, chapter extraction, and contradiction validation
- `src/Althes.Session/` — Narrative session engine, suggestions, periodic goal checks, and AI story goal generation
- `src/Althes.Api/` — ASP.NET Core (.NET 10) REST API (`/api/v1`) with strict spoiler isolation between safe story views and Manage Story
- `src/Althes.Web/` — React 19 + TypeScript + Vite management frontend (Armali-inspired coastal light design system)
- `src/Althes.Benchmarks/`, `src/Althes.MemoryHarness/`, `src/Althes.SessionHarness/` — CLI harnesses for Phases 0–2
- `tests/` — Unit and integration test suites (`Althes.Inference.Tests`, `Althes.Memory.Tests`, `Althes.Session.Tests`, `Althes.Api.Tests`)

## Running the Phase 3 web application locally

1. Start the ASP.NET Core API (`http://127.0.0.1:5088`):

```powershell
dotnet run --project src/Althes.Api --launch-profile http
```

2. Start the Vite TypeScript frontend (`http://127.0.0.1:5173`):

```powershell
cd src/Althes.Web
npm install
npm run dev
```

*(Optional)* Start `llama-server` on `http://127.0.0.1:8080` to enable AI-assisted story goal generation. All Library, Story, and Manage Story CRUD features work offline even without the local LLM running.
