using ContractLens.Infrastructure.Parsing;

namespace ContractLens.Tests;

public class MoneyParserTests
{
    [Theory]
    [InlineData("9 200 kronor per månad", 9200, "SEK", "month")]
    [InlineData("950 kronor per timme exklusive moms", 950, "SEK", "hour")]
    [InlineData("42 000 kronor", 42000, "SEK", null)]
    [InlineData("Månadslönen är 42 000 kronor", 42000, "SEK", "month")]
    [InlineData("1 200,00 EUR", 1200, "EUR", null)]
    [InlineData("12 000 kr per år", 12000, "SEK", "year")]
    public void Parse_ValidText_ReturnsMoney(string text, double amount, string currency, string? period)
    {
        var money = MoneyParser.Parse(text);

        Assert.NotNull(money);
        Assert.Equal((decimal)amount, money.Amount);
        Assert.Equal(currency, money.Currency);
        Assert.Equal(period, money.Period);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ingen summa angiven")]
    public void Parse_TextWithoutAmount_ReturnsNull(string? text)
    {
        Assert.Null(MoneyParser.Parse(text));
    }

    [Theory]
    [InlineData("Hyran är 9 200 kronor per månad.", "month")]
    [InlineData("Månadslönen är 42 000 kronor.", "month")]
    [InlineData("Kunden betalar 950 kronor per timme.", "hour")]
    [InlineData("Köpesumman är 85 000 kronor.", null)]
    public void PeriodIn_Text_ReturnsPeriod(string text, string? period)
    {
        Assert.Equal(period, MoneyParser.PeriodIn(text));
    }
}
