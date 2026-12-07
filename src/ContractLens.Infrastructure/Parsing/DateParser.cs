using System.Globalization;
using System.Text.RegularExpressions;

namespace ContractLens.Infrastructure.Parsing;

/// <summary>Finds and parses a date inside text like "senast den 30 september 2027".</summary>
public static class DateParser
{
    private static readonly CultureInfo[] Cultures = [new("sv-SE"), new("en-US")];
    private static readonly string[] Formats = ["yyyy-MM-dd", "d MMMM yyyy", "MMMM d yyyy"];

    // "2027-02-01"
    private static readonly Regex IsoDate = new(@"\d{4}-\d{2}-\d{2}");
    // "30 september 2027" or "January 15, 2027"
    private static readonly Regex WrittenDate = new(@"\d{1,2}\s+\p{L}+\s+\d{4}|\p{L}+\s+\d{1,2},?\s+\d{4}");

    public static DateOnly? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        // Look for anything that looks like a date, then try to parse it.
        // Words around the date ("senast den", "och löper tills vidare") are ignored.
        foreach (Match match in IsoDate.Matches(text).Concat(WrittenDate.Matches(text)))
        {
            var candidate = Regex.Replace(match.Value.Replace(",", " "), @"\s+", " ").Trim();

            foreach (var culture in Cultures)
            {
                if (DateOnly.TryParseExact(candidate, Formats, culture, DateTimeStyles.None, out var date))
                    return date;
            }
        }

        return null;
    }
}
