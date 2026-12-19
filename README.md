# Althes

Interactive story engine powered by local AI models.

## Repository layout

- `Althes.slnx` — .NET 10 solution
- `src/Althes.Inference/` — Thin LLM provider abstraction (`ILlmProvider`) with implementations for `llama.cpp` server (`/v1/chat/completions`) and Ollama (`/api/chat`)
- `src/Althes.Benchmarks/` — Phase 0 screening harness for prose (R6, ES/EN), strict JSON structured output (R7), and context latency / prompt cache reuse (R3)
- `tests/Althes.Inference.Tests/` — Unit tests for provider request/payload contracts

## Running the Phase 0 benchmark harness

```powershell
dotnet run --project src/Althes.Benchmarks -- `
  --provider llama `
  --url http://127.0.0.1:8081 `
  --model gemma-4-12b-q4km `
  --label llama-gemma4-12b-q4km `
  --num-ctx 16384 `
  --thinking false `
  --out benchmarks/results/llama-gemma4-12b-q4km.md
```
