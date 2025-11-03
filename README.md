# DotNet-RAG-ClinicalAssistant

Minimal .NET 8 RAG demo combining ML.NET, OpenAI embeddings & chat, and a small SQLite vector store.

Prerequisites
- .NET 8 SDK
- An OpenAI API key set in the environment as `OPENAI_API_KEY`

Run locally (PowerShell):

```powershell
dotnet restore
dotnet run --project DotNet-RAG-ClinicalAssistant.csproj
# then POST to http://localhost:5000/query with JSON {"query":"your question"}
```

Notes
- Uses public HAPI FHIR in examples for retrieving patient context (no auth required) where applicable.
- CI workflow runs a build and smoke example run (requires OPENAI_API_KEY secret to run example step).
