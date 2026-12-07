using ContractLens.Infrastructure.Parsing;

namespace ContractLens.Tests;

public class DateParserTests
{
    [Theory]
    [InlineData("2027-02-01", 2027, 2, 1)]
    [InlineData("den 1 februari 2027", 2027, 2, 1)]
    [InlineData("1 mars 2027", 2027, 3, 1)]
    [InlineData("från och med den 7 april 2027", 2027, 4, 7)]
    [InlineData("15 January 2027", 2027, 1, 15)]
    [InlineData("January 15, 2027", 2027, 1, 15)]
    [InlineData("senast den 30 september 2027", 2027, 9, 30)]
    [InlineData("från och med den 1 februari 2027 och löper tills vidare", 2027, 2, 1)]
    [InlineData("Uppdraget påbörjas den 7 april 2027", 2027, 4, 7)]
    public void Parse_ValidText_ReturnsDate(string text, int year, int month, int day)
    {
        Assert.Equal(new DateOnly(year, month, day), DateParser.Parse(text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("tills vidare")]
    public void Parse_TextWithoutDate_ReturnsNull(string? text)
    {
        Assert.Null(DateParser.Parse(text));
    }
}