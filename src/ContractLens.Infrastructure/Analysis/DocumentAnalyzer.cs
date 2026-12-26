using ContractLens.Core.Abstractions;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.TextExtraction;

namespace ContractLens.Infrastructure.Analysis;

/// <summary>The result: the document (for showing the text) and the verified facts.</summary>
public sealed record ContractAnalysis(SourceDocument Document, ContractSummary Summary);

/// <summary>Runs the whole chain: file → text → chunks → AI → verification.</summary>
public sealed class DocumentAnalyzer(IEnumerable<ITextExtractor> extractors, IDocumentSummarizer summarizer)
{
    public async Task<ContractAnalysis> AnalyzeContractAsync(Stream file, string fileName, CancellationToken ct = default)
    {
        var extractor = extractors.FirstOrDefault(e => e.CanHandle(fileName))
            ?? throw new NotSupportedException($"Filtypen stöds inte: {Path.GetExtension(fileName)}");

        var text = await extractor.ExtractTextAsync(file, ct);

        var document = new SourceDocument
        {
            FileName = fileName,
            Type = DocumentType.Contract,
            Chunks = TextChunker.Split(text)
        };

        var summary = await summarizer.SummarizeAsync<ContractSummary>(document, ct);
        return new ContractAnalysis(document, summary);
    }
}
