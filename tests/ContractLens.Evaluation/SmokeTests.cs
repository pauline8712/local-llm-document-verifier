using System.Text.Encodings.Web;
using System.Text.Json;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Ai;
using ContractLens.Infrastructure.TextExtraction;
using OllamaSharp;
using Xunit.Abstractions;

namespace ContractLens.Evaluation;

public class SmokeTests(ITestOutputHelper output)
{
    [Fact]
    public async Task Summarize_LeaseContract_PrintsResult()
    {
        // Arrange: läs hyresavtalet och dela upp det i stycken
        var path = Path.Combine(FindRepoRoot(), "data", "contracts", "hyresavtal-01.txt");
        var text = await File.ReadAllTextAsync(path);

        var document = new SourceDocument
        {
            FileName = Path.GetFileName(path),
            Type = DocumentType.Contract,
            Chunks = TextChunker.Split(text)
        };

        var http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434"),
            Timeout = TimeSpan.FromMinutes(10)
        };
        var client = new OllamaApiClient(http, "qwen2.5:7b");        
        var summarizer = new OllamaDocumentSummarizer(client);

        // Act: låt AI:n fylla i formuläret
        var summary = await summarizer.SummarizeAsync<ContractSummary>(document);

        // Assert: skriv ut svaret så att vi kan jämföra med facit
        var json = JsonSerializer.Serialize(summary, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        output.WriteLine(json);
        Assert.NotNull(summary);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ContractLens.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Could not find repo root.");
    }
}