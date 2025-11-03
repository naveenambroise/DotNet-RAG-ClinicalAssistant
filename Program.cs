using Microsoft.Data.Sqlite;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<Services.OpenAiClient>();
builder.Services.AddSingleton<Services.VectorStore>();
builder.Services.AddSingleton<Services.Retriever>();
builder.Services.AddSingleton<Services.MlNetTrainer>();

var app = builder.Build();

app.MapGet("/", () => "DotNet RAG Clinical Assistant - running");

app.MapPost("/query", async (QueryRequest req, Services.Retriever retriever, Services.OpenAiClient openai) =>
{
    var docs = retriever.Retrieve(req.Query, 3);
    var prompt = $"Context:\n{string.Join("\n---\n", docs)}\n\nQuestion: {req.Query}";
    var resp = await openai.ChatAsync(prompt);
    return Results.Ok(new { answer = resp, retrieved = docs });
});

app.MapPost("/train", (Services.MlNetTrainer trainer) =>
{
    trainer.TrainSampleModel();
    return Results.Ok(new { status = "trained" });
});

app.Run();

record QueryRequest(string Query);
