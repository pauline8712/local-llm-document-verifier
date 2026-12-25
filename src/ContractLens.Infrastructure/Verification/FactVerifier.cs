using System.Globalization;
using System.Text.RegularExpressions;
using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;

namespace ContractLens.Infrastructure.Verification;

/// <summary>
/// Checks one extracted fact against the document and sets its verification status:
/// NotFoundInSource if the cited chunk does not exist, Verified if the value is written in the chunk
/// (and the chunk is about the right topic, when keywords are given), otherwise Uncertain.
/// </summary>
public static class FactVerifier
{
    private static readonly CultureInfo Swedish = new("sv-SE");
    private static readonly CultureInfo English = new("en-US");

    /// <param name="keywords">
    /// Optional words that show the chunk is about the right topic, e.g. "ansvar" for a liability limit.
    /// If none of them is in the chunk, the fact is Uncertain even if the value is there.
    /// </param>
    public static Fact<T> Verify<T>(Fact<T> fact, SourceDocument document, IReadOnlyCollection<string>? keywords = null)
    {
        var chunk = document.GetChunk(fact.SourceChunkId);
        if (chunk is null)
            return fact with { Status = VerificationStatus.NotFoundInSource };

        var chunkText = Normalize(chunk.Text);
        var found = SearchTerms(fact.Value!).Any(term => chunkText.Contains(Normalize(term)));
        var rightTopic = keywords is null || keywords.Count == 0 || keywords.Any(k => chunkText.Contains(k));

        return fact with { Status = found && rightTopic ? VerificationStatus.Verified : VerificationStatus.Uncertain };
    }

    // The ways a value can be written in a document
    private static IEnumerable<string> SearchTerms(object value) => value switch
    {
        string text => [text],
        Party party => [party.Name],
        Money money => [FormatAmount(money.Amount, grouped: true), FormatAmount(money.Amount, grouped: false)],
        DateOnly date =>
        [
            date.ToString("yyyy-MM-dd"),
            date.ToString("d MMMM yyyy", Swedish),
            date.ToString("d MMMM yyyy", English),
            date.ToString("MMMM d, yyyy", English)
        ],
        _ => [value.ToString() ?? ""]
    };

    // 9200 -> "9 200" (grouped) or "9200"
    private static string FormatAmount(decimal amount, bool grouped)
    {
        var format = new NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalSeparator = "," };
        var pattern = (grouped ? "#,0" : "0") + (amount % 1 == 0 ? "" : ".00");
        return amount.ToString(pattern, format);
    }

    // "Hyran är  9\u00A0200 Kronor" -> "hyran är 9 200 kronor"
    private static string Normalize(string text) =>
        Regex.Replace(text.Replace('\u00A0', ' '), @"\s+", " ").Trim().ToLowerInvariant();
}
