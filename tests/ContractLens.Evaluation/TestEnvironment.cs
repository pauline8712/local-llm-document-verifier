using ContractLens.Infrastructure.Ai;
using OllamaSharp;

namespace ContractLens.Evaluation;

/// <summary>Shared setup for tests that talk to the local LLM.</summary>
public static class TestEnvironment
{
    public static string RepoRoot { get; } = FindRepoRoot();

    public static OllamaDocumentSummarizer CreateSummarizer(string model = "llama3.1:8b")
    {
        var http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434"),
            Timeout = TimeSpan.FromMinutes(10)
        };
        return new OllamaDocumentSummarizer(new OllamaApiClient(http, model));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ContractLens.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Could not find repo root.");
    }
}