using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;

namespace ContractLens.Core.Abstractions;

/// <summary>Asks the LLM to fill in a summary schema from the document.</summary>
public interface IDocumentSummarizer
{
    Task<TSummary> SummarizeAsync<TSummary>(SourceDocument document, CancellationToken ct = default)
        where TSummary : IDocumentSummary;
}