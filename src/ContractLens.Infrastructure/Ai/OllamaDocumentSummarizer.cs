using System.Text;
using ContractLens.Core.Abstractions;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using Microsoft.Extensions.AI;

namespace ContractLens.Infrastructure.Ai;

/// <summary>Asks a local LLM (via IChatClient) to fill in a summary schema.</summary>
public sealed class OllamaDocumentSummarizer(IChatClient chatClient) : IDocumentSummarizer
{
    public async Task<TSummary> SummarizeAsync<TSummary>(SourceDocument document, CancellationToken ct = default)
        where TSummary : IDocumentSummary
    {
        var prompt = BuildPrompt(document);
        var response = await chatClient.GetResponseAsync<TSummary>(prompt, cancellationToken: ct);
        return response.Result;
    }

    private static string BuildPrompt(SourceDocument document)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Du extraherar uppgifter ur ett dokument.");
        sb.AppendLine("Regler:");
        sb.AppendLine("- Använd ENDAST information som står i texten. Hitta aldrig på något.");
        sb.AppendLine("- Om en uppgift saknas i texten: sätt fältet till null.");
        sb.AppendLine("- Ange för varje uppgift sourceChunkId: numret på stycket där uppgiften står.");
        sb.AppendLine("- Datum skrivs ÅÅÅÅ-MM-DD. Valuta skrivs som kod, t.ex. SEK eller EUR.");
        sb.AppendLine();
        sb.AppendLine("Dokument:");
        foreach (var chunk in document.Chunks)
        {
            sb.AppendLine($"[{chunk.Id}] {chunk.Text}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}