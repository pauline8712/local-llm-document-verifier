using ContractLens.Infrastructure.Parsing;

namespace ContractLens.Tests;

public class NoValueTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("SAKNAS")]
    [InlineData("saknas.")]
    [InlineData("Ingen uppgift.")]
    [InlineData("ingen angiven strafflighet för utsatt anställning i avtalet.")]
    [InlineData("Framgår inte av avtalet")]
    [InlineData("N/A")]
    [InlineData("-")]
    public void Clean_NoValueAnswer_ReturnsNull(string? text)
    {
        Assert.Null(NoValue.Clean(text));
    }

    [Theory]
    [InlineData("tre månader")]
    [InlineData("30 dagars skriftligt varsel")]
    [InlineData("begränsat till 200 000 kronor")]
    [InlineData("Sara Holm (hyresgäst)")]
    public void Clean_RealValue_KeepsText(string text)
    {
        Assert.Equal(text, NoValue.Clean(text));
    }
}
