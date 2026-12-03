using System.Text;
using ContractLens.Core.Abstractions;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using Microsoft.Extensions.AI;

namespace ContractLens.Infrastructure.Ai;

/// <summary>Asks a local LLM (via IChatClient) to extract facts, then maps them to the domain model.</summary>
public sealed class OllamaDocumentSummarizer(IChatClient chatClient) : IDocumentSummarizer
{
    public async Task<TSummary> SummarizeAsync<TSummary>(SourceDocument document, CancellationToken ct = default)
        where TSummary : IDocumentSummary
    {
        var prompt = BuildPrompt(document);
        var options = new ChatOptions { Temperature = 0 };

        if (typeof(TSummary) == typeof(ContractSummary))
        {
            var response = await chatClient.GetResponseAsync<ContractExtraction>(prompt, options: options, cancellationToken: ct);
            return (TSummary)(object)ContractMapper.ToSummary(response.Result);
        }

        throw new NotSupportedException($"{typeof(TSummary).Name} is not supported yet.");
    }

    private static string BuildPrompt(SourceDocument document)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Du hittar uppgifter i ett dokument.");
        sb.AppendLine("Regler:");
        sb.AppendLine("- Använd ENDAST information som står i texten. Hitta aldrig på något.");
        sb.AppendLine("- Kopiera texten ordagrant när fältet ber om det.");
        sb.AppendLine("- Ange för varje uppgift numret på stycket där den står (fälten som slutar på Chunk).");
        sb.AppendLine("- Lämna fältet tomt om uppgiften inte finns i texten.");
        sb.AppendLine("- Datum skrivs ÅÅÅÅ-MM-DD.");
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