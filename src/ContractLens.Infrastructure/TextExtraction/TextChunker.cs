using System.Text.RegularExpressions;
using ContractLens.Core.Documents;

namespace ContractLens.Infrastructure.TextExtraction;

/// <summary>Splits text into numbered chunks at blank lines.</summary>
public static class TextChunker
{
    public static IReadOnlyList<DocumentChunk> Split(string text)
    {
        var paragraphs = Regex.Split(text.Replace("\r\n", "\n"), @"\n\s*\n")
            .Select(p => p.Trim())
            .Where(p => p.Length > 0);

        return paragraphs
            .Select((p, index) => new DocumentChunk(index + 1, p))
            .ToList();
    }
}