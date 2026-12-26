using System.Text;
using ContractLens.Core.Abstractions;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Analysis;
using ContractLens.Infrastructure.TextExtraction;

namespace ContractLens.Tests;

public class DocumentAnalyzerTests
{
    // Fake AI: remembers the document instead of calling Ollama
    private sealed class FakeSummarizer : IDocumentSummarizer
    {
        public SourceDocument? Received { get; private set; }

        public Task<TSummary> SummarizeAsync<TSummary>(SourceDocument document, CancellationToken ct = default)
            where TSummary : IDocumentSummary
        {
            Received = document;
            return Task.FromResult(default(TSummary)!);
        }
    }

    private static Stream ToStream(string text) => new MemoryStream(Encoding.UTF8.GetBytes(text));

    [Fact]
    public async Task Splits_the_file_into_chunks_and_sends_it_to_the_summarizer()
    {
        var fake = new FakeSummarizer();
        var analyzer = new DocumentAnalyzer([new PlainTextExtractor()], fake);

        var result = await analyzer.AnalyzeContractAsync(ToStream("§1 Parter\n\n§2 Hyra"), "avtal.txt");

        Assert.Equal(2, result.Document.Chunks.Count);
        Assert.Equal("avtal.txt", result.Document.FileName);
        Assert.Same(result.Document, fake.Received);
    }

    [Fact]
    public async Task Rejects_unsupported_file_types()
    {
        var analyzer = new DocumentAnalyzer([new PlainTextExtractor()], new FakeSummarizer());

        await Assert.ThrowsAsync<NotSupportedException>(
            () => analyzer.AnalyzeContractAsync(ToStream("x"), "avtal.pdf"));
    }
}
