using System.Text;
using ContractLens.Core.Abstractions;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Verification;
using Microsoft.Extensions.AI;

namespace ContractLens.Infrastructure.Ai;

/// <summary>Asks a local LLM (via IChatClient) to quote facts, maps them to the domain model and verifies every fact.</summary>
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
            var summary = ContractMapper.ToSummary(response.Result, document.Chunks);
            return (TSummary)(object)ContractVerifier.Verify(summary, document);
        }

        throw new NotSupportedException($"{typeof(TSummary).Name} is not supported yet.");
    }

    private static string BuildPrompt(SourceDocument document)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Du hittar uppgifter i ett dokument.");
        sb.AppendLine("Regler:");
        sb.AppendLine("- Använd ENDAST information som står i texten. Hitta aldrig på något.");
        sb.AppendLine("- Citera texten ordagrant, precis som den står i dokumentet.");
        sb.AppendLine("- Om en uppgift inte står i texten: skriv SAKNAS. Gissa aldrig.");
        sb.AppendLine();
        sb.AppendLine("Dokument:");
        sb.AppendLine(string.Join("\n\n", document.Chunks.Select(c => c.Text)));
        return sb.ToString();
    }
}
