using ContractLens.Web.Components;
using ContractLens.Core.Abstractions;
using ContractLens.Infrastructure.Ai;
using ContractLens.Infrastructure.Analysis;
using ContractLens.Infrastructure.TextExtraction;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// AI: read the Ollama settings from appsettings.json
var ollama = builder.Configuration.GetSection("Ollama");

builder.Services.AddSingleton<IChatClient>(_ =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(ollama["Url"]!),
        Timeout = TimeSpan.FromMinutes(ollama.GetValue("TimeoutMinutes", 10))
    };
    return new OllamaApiClient(http, ollama["Model"]!);
});

builder.Services.AddSingleton<IDocumentSummarizer, OllamaDocumentSummarizer>();
builder.Services.AddSingleton<ITextExtractor, PlainTextExtractor>();
builder.Services.AddSingleton<DocumentAnalyzer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
