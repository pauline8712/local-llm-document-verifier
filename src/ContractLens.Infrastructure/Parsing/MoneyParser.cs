using System.Globalization;
using System.Text.RegularExpressions;
using ContractLens.Core.Extraction;

namespace ContractLens.Infrastructure.Parsing;

/// <summary>Turns text like "9 200 kronor per månad" into a Money value.</summary>
public static class MoneyParser
{
    // Matches "9 200", "1 200,00", "950" or "42 000"
    private static readonly Regex Number = new(@"\d{1,3}(?:[ \u00A0]\d{3})+(?:,\d+)?|\d+(?:,\d+)?");

    public static Money? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var match = Number.Match(text);
        if (!match.Success) return null;

        var digits = match.Value.Replace(" ", "").Replace("\u00A0", "").Replace(",", ".");
        var amount = decimal.Parse(digits, CultureInfo.InvariantCulture);

        var lower = text.ToLowerInvariant();
        return new Money(amount, FindCurrency(lower), FindPeriod(lower));
    }

    /// <summary>Finds a period ("month", "year", "hour") anywhere in a text, e.g. a whole chunk.</summary>
    public static string? PeriodIn(string text) => FindPeriod(text.ToLowerInvariant());

    private static string FindCurrency(string text) =>
        Regex.IsMatch(text, @"\beur\b|€") ? "EUR" :
        Regex.IsMatch(text, @"\busd\b|\$") ? "USD" :
        "SEK";

    private static string? FindPeriod(string text) =>
        Regex.IsMatch(text, @"\btim(me|mar)?\b|\bhour") ? "hour" :
        Regex.IsMatch(text, @"\bmån(ad|ader)?\b|månadslön|\bmonth") ? "month" :
        Regex.IsMatch(text, @"\bår\b|\bårlig|\byear") ? "year" :
        null;
}