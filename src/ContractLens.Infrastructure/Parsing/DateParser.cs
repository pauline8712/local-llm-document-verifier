using System.Globalization;
using System.Text.RegularExpressions;

namespace ContractLens.Infrastructure.Parsing;

/// <summary>Turns text like "den 1 februari 2027" or "2027-02-01" into a DateOnly.</summary>
public static class DateParser
{
    private static readonly CultureInfo[] Cultures = [new("sv-SE"), new("en-US")];
    private static readonly string[] Formats = ["yyyy-MM-dd", "d MMMM yyyy", "MMMM d yyyy"];

    public static DateOnly? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        // Remove filler words: "från och med den 1 februari 2027" -> "1 februari 2027"
        var cleaned = Regex.Replace(text, @"\b(från och med|den|the)\b", "", RegexOptions.IgnoreCase);
        cleaned = Regex.Replace(cleaned.Replace(",", " "), @"\s+", " ").Trim();

        foreach (var culture in Cultures)
        {
            if (DateOnly.TryParseExact(cleaned, Formats, culture, DateTimeStyles.None, out var date))
                return date;
        }

        return null;
    }
}