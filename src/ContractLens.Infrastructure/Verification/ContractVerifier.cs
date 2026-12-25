using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;

namespace ContractLens.Infrastructure.Verification;

/// <summary>Verifies every fact in a ContractSummary against the document.</summary>
public static class ContractVerifier
{
    // Words that show a chunk is about the right topic for each field (lower case, Swedish and English).
    // A fact taken from a chunk with none of its field's words is marked Uncertain.
    private static readonly string[] PriceWords = ["hyra", "lön", "arvode", "ersättning", "pris", "betala", "kostnad", "rent", "salary", "fee", "price", "pay"];
    private static readonly string[] NoticeWords = ["uppsäg", "säga upp", "varsel", "notice", "terminat"];
    private static readonly string[] LiabilityWords = ["ansvar", "begräns", "skadestånd", "liabil"];
    private static readonly string[] PenaltyWords = ["vite", "avgift", "dröjsmål", "ränta", "penalt", "late"];

    public static ContractSummary Verify(ContractSummary summary, SourceDocument document)
    {
        // Missing facts (null) stay null; everything else gets a verification status.
        Fact<T>? Check<T>(Fact<T>? fact, string[]? keywords = null) =>
            fact is null ? null : FactVerifier.Verify(fact, document, keywords);

        return summary with
        {
            Parties = summary.Parties.Select(p => FactVerifier.Verify(p, document)).ToList(),
            StartDate = Check(summary.StartDate),
            EndDate = Check(summary.EndDate),
            Price = Check(summary.Price, PriceWords),
            NoticePeriod = Check(summary.NoticePeriod, NoticeWords),
            LiabilityLimit = Check(summary.LiabilityLimit, LiabilityWords),
            Penalty = Check(summary.Penalty, PenaltyWords)
        };
    }
}
