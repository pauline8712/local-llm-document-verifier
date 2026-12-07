using ContractLens.Infrastructure.Parsing;

namespace ContractLens.Tests;

public class PartyParserTests
{
    [Theory]
    [InlineData("Sara Holm (hyresgäst)", "Sara Holm", "hyresgäst")]
    [InlineData("Lindgårdens Fastigheter AB (hyresvärd)", "Lindgårdens Fastigheter AB", "hyresvärd")]
    [InlineData("Brightwave Consulting AB (\"Konsulten\")", "Brightwave Consulting AB", "Konsulten")]
    [InlineData("Nordljus Data AB", "Nordljus Data AB", "")]
    public void Parse_ValidText_ReturnsParty(string text, string name, string role)
    {
        var party = PartyParser.Parse(text);

        Assert.NotNull(party);
        Assert.Equal(name, party.Name);
        Assert.Equal(role, party.Role);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Parse_EmptyText_ReturnsNull(string? text)
    {
        Assert.Null(PartyParser.Parse(text));
    }
}