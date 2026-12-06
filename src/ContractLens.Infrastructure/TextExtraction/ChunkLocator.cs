using System.Text.RegularExpressions;
using ContractLens.Core.Documents;

namespace ContractLens.Infrastructure.TextExtraction;

/// <summary>Finds which chunk a quoted text comes from.</summary>
public static class ChunkLocator
{
    public static int? Find(string? quote, IReadOnlyList<DocumentChunk> chunks)
    {
        if (string.IsNullOrWhiteSpace(quote)) return null;

        var needle = Normalize(quote);
        return chunks.FirstOrDefault(c => Normalize(c.Text).Contains(needle))?.Id;
    }

    // "Tre  Månader\n" -> "tre månader", so small differences in spacing and case don't matter
    private static string Normalize(string text) =>
        Regex.Replace(text, @"\s+", " ").Trim().ToLowerInvariant();
}