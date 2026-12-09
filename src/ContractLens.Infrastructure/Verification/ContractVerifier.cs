using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;

namespace ContractLens.Infrastructure.Verification;

/// <summary>Verifies every fact in a ContractSummary against the document.</summary>
public static class ContractVerifier
{
    public static ContractSummary Verify(ContractSummary summary, SourceDocument document)
    {
        // Missing facts (null) stay null; everything else gets a verification status.
        Fact<T>? Check<T>(Fact<T>? fact) => fact is null ? null : FactVerifier.Verify(fact, document);

        return summary with
        {
            Parties = summary.Parties.Select(p => FactVerifier.Verify(p, document)).ToList(),
            StartDate = Check(summary.StartDate),
            EndDate = Check(summary.EndDate),
            Price = Check(summary.Price),
            NoticePeriod = Check(summary.NoticePeriod),
            LiabilityLimit = Check(summary.LiabilityLimit),
            Penalty = Check(summary.Penalty)
        };
    }
}
