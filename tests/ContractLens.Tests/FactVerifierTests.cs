using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Verification;

namespace ContractLens.Tests;

public class FactVerifierTests
{
    private static readonly SourceDocument Document = new()
    {
        FileName = "hyresavtal.txt",
        Type = DocumentType.Contract,
        Chunks =
        [
            new(1, "§1 Parter\nDetta avtal har ingåtts mellan Lindgårdens Fastigheter AB (hyresvärd) och Sara Holm (hyresgäst)."),
            new(2, "§3 Hyrestid\nHyresavtalet gäller från och med den 1 februari 2027 och löper tills vidare."),
            new(3, "§4 Hyra\nHyran är 9 200 kronor per månad."),
            new(4, "§5 Uppsägning\nUppsägningstiden är tre månader för båda parter.")
        ]
    };

    [Fact]
    public void Verify_ChunkDoesNotExist_ReturnsNotFoundInSource()
    {
        var fact = new Fact<string>("sex månader", 0);

        Assert.Equal(VerificationStatus.NotFoundInSource, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_TextInCitedChunk_ReturnsVerified()
    {
        var fact = new Fact<string>("tre månader", 4);

        Assert.Equal(VerificationStatus.Verified, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_TextNotInCitedChunk_ReturnsUncertain()
    {
        var fact = new Fact<string>("sex månader", 4);

        Assert.Equal(VerificationStatus.Uncertain, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_AmountInCitedChunk_ReturnsVerified()
    {
        var fact = new Fact<Money>(new Money(9200, "SEK", "month"), 3);

        Assert.Equal(VerificationStatus.Verified, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_WrongAmount_ReturnsUncertain()
    {
        var fact = new Fact<Money>(new Money(9500, "SEK", "month"), 3);

        Assert.Equal(VerificationStatus.Uncertain, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_DateWrittenInSwedish_ReturnsVerified()
    {
        var fact = new Fact<DateOnly>(new DateOnly(2027, 2, 1), 2);

        Assert.Equal(VerificationStatus.Verified, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_WrongDate_ReturnsUncertain()
    {
        var fact = new Fact<DateOnly>(new DateOnly(2027, 3, 1), 2);

        Assert.Equal(VerificationStatus.Uncertain, FactVerifier.Verify(fact, Document).Status);
    }

    [Fact]
    public void Verify_PartyNameInCitedChunk_ReturnsVerified()
    {
        var fact = new Fact<Party>(new Party("Sara Holm", "hyresgäst"), 1);

        Assert.Equal(VerificationStatus.Verified, FactVerifier.Verify(fact, Document).Status);
    }
}
