using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Verification;

namespace ContractLens.Tests;

public class ContractVerifierTests
{
    private static readonly SourceDocument Document = new()
    {
        FileName = "hyresavtal.txt",
        Type = DocumentType.Contract,
        Chunks =
        [
            new(1, "§1 Parter\nDetta avtal har ingåtts mellan Lindgårdens Fastigheter AB (hyresvärd) och Sara Holm (hyresgäst)."),
            new(2, "§3 Hyrestid\nHyresavtalet gäller från och med den 1 februari 2027 och löper tills vidare."),
            new(3, "§4 Hyra\nHyran är 9 200 kronor per månad.")
        ]
    };

    [Fact]
    public void Verify_MixedFacts_SetsStatusOnEveryFact()
    {
        var summary = new ContractSummary(
            Parties: [new Fact<Party>(new Party("Sara Holm", "hyresgäst"), 1)],
            StartDate: new Fact<DateOnly>(new DateOnly(2027, 2, 1), 2),
            EndDate: null,
            Price: new Fact<Money>(new Money(9200, "SEK", "month"), 3),
            NoticePeriod: new Fact<string>("6 månader", 0),   // made up: not in the document
            LiabilityLimit: null,
            Penalty: null);

        var verified = ContractVerifier.Verify(summary, Document);

        Assert.Equal(VerificationStatus.Verified, verified.Parties[0].Status);
        Assert.Equal(VerificationStatus.Verified, verified.StartDate!.Status);
        Assert.Equal(VerificationStatus.Verified, verified.Price!.Status);
        Assert.Equal(VerificationStatus.NotFoundInSource, verified.NoticePeriod!.Status);
        Assert.Null(verified.EndDate);
        Assert.Null(verified.LiabilityLimit);
    }

    [Fact]
    public void Verify_DoesNotChangeTheOriginalSummary()
    {
        var summary = new ContractSummary(
            Parties: [],
            StartDate: new Fact<DateOnly>(new DateOnly(2027, 2, 1), 2),
            EndDate: null, Price: null, NoticePeriod: null, LiabilityLimit: null, Penalty: null);

        ContractVerifier.Verify(summary, Document);

        Assert.Equal(VerificationStatus.Unverified, summary.StartDate!.Status);
    }
}
