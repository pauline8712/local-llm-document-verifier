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

    // A lease with a chunk about late payment and one about liability, to test the field keywords
    private static readonly SourceDocument LeaseWithFees = new()
    {
        FileName = "hyresavtal.txt",
        Type = DocumentType.Contract,
        Chunks =
        [
            new(1, "§6 Dröjsmål\nVid försenad betalning utgår en påminnelseavgift om 60 kronor."),
            new(2, "§7 Ansvar\nHyresvärdens ansvar är begränsat till 50 000 kronor.")
        ]
    };

    private static ContractSummary WithLiability(string value, int chunk) => new(
        Parties: [], StartDate: null, EndDate: null, Price: null, NoticePeriod: null,
        LiabilityLimit: new Fact<string>(value, chunk), Penalty: null);

    [Fact]
    public void Verify_LiabilityFromChunkAboutLatePayment_IsUncertain()
    {
        // "60 kronor" is in the document, but in a chunk about late payment, not liability
        var verified = ContractVerifier.Verify(WithLiability("60 kronor", 1), LeaseWithFees);

        Assert.Equal(VerificationStatus.Uncertain, verified.LiabilityLimit!.Status);
    }

    [Fact]
    public void Verify_LiabilityFromChunkAboutLiability_IsVerified()
    {
        var verified = ContractVerifier.Verify(WithLiability("50 000 kronor", 2), LeaseWithFees);

        Assert.Equal(VerificationStatus.Verified, verified.LiabilityLimit!.Status);
    }

    [Fact]
    public void Verify_PenaltyFromChunkAboutLatePayment_IsVerified()
    {
        var summary = WithLiability("50 000 kronor", 2) with { Penalty = new Fact<string>("påminnelseavgift om 60 kronor", 1) };

        var verified = ContractVerifier.Verify(summary, LeaseWithFees);

        Assert.Equal(VerificationStatus.Verified, verified.Penalty!.Status);
    }
}
