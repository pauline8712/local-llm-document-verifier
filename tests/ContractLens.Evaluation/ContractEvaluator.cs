using System.Text.RegularExpressions;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;

namespace ContractLens.Evaluation;

/// <summary>Compares the LLM result with the ground truth, field by field.</summary>
public static class ContractEvaluator
{
    // Matches "60", "9 200" or "200 000"
    private static readonly Regex Number = new(@"\d{1,3}(?:[ \u00A0]\d{3})+|\d+");

    // So that "tre månader" counts as the same as "3 månader"
    private static readonly Dictionary<string, string> NumberWords = new()
    {
        ["en"] = "1", ["ett"] = "1", ["två"] = "2", ["tre"] = "3", ["fyra"] = "4", ["fem"] = "5",
        ["sex"] = "6", ["sju"] = "7", ["åtta"] = "8", ["nio"] = "9", ["tio"] = "10", ["tolv"] = "12"
    };

    public static Dictionary<string, FieldOutcome> Compare(ExpectedContract expected, ContractSummary actual) => new()
    {
        ["Parties"]        = CompareParties(expected.Parties, actual.Parties),
        ["StartDate"]      = CompareValue(expected.StartDate, actual.StartDate?.Value),
        ["EndDate"]        = CompareValue(expected.EndDate, actual.EndDate?.Value),
        ["Price"]          = CompareValue(expected.Price, actual.Price?.Value),
        // Text fields: the wording varies, so every number in the ground truth must appear in the answer.
        ["NoticePeriod"]   = CompareText(expected.NoticePeriod, actual.NoticePeriod?.Value),
        ["LiabilityLimit"] = CompareText(expected.LiabilityLimit, actual.LiabilityLimit?.Value),
        ["Penalty"]        = CompareText(expected.Penalty, actual.Penalty?.Value),
    };

    /// <summary>The verification status per field, so the evaluation can see which errors were caught.</summary>
    public static Dictionary<string, VerificationStatus?> Statuses(ContractSummary actual) => new()
    {
        // For parties, the worst status counts (Verified < Uncertain < NotFoundInSource)
        ["Parties"]        = actual.Parties.Count == 0 ? null : actual.Parties.Max(p => p.Status),
        ["StartDate"]      = actual.StartDate?.Status,
        ["EndDate"]        = actual.EndDate?.Status,
        ["Price"]          = actual.Price?.Status,
        ["NoticePeriod"]   = actual.NoticePeriod?.Status,
        ["LiabilityLimit"] = actual.LiabilityLimit?.Status,
        ["Penalty"]        = actual.Penalty?.Status,
    };

    private static FieldOutcome CompareValue(object? expected, object? actual) =>
        Presence(expected, actual)
        ?? (expected!.Equals(actual) ? FieldOutcome.Correct : FieldOutcome.Wrong);

    private static FieldOutcome CompareText(string? expected, string? actual) =>
        Presence(expected, actual)
        ?? (Numbers(expected!).IsSubsetOf(Numbers(actual!)) ? FieldOutcome.Correct : FieldOutcome.Wrong);

    // Handles the cases where one or both values are missing. Returns null when both have values.
    private static FieldOutcome? Presence(object? expected, object? actual) => (expected, actual) switch
    {
        (null, null) => FieldOutcome.Correct,
        (null, _)    => FieldOutcome.Hallucinated,
        (_, null)    => FieldOutcome.Missed,
        _            => null
    };

    // "högst 20 000 kr, tre månader" -> { "20000", "3" }
    private static HashSet<string> Numbers(string text)
    {
        var withDigits = Regex.Replace(text.ToLowerInvariant(), @"\p{L}+",
            m => NumberWords.TryGetValue(m.Value, out var digit) ? digit : m.Value);

        return Number.Matches(withDigits)
            .Select(m => m.Value.Replace(" ", "").Replace("\u00A0", ""))
            .ToHashSet();
    }

    private static FieldOutcome CompareParties(List<ExpectedParty> expected, IReadOnlyList<Fact<Party>> actual)
    {
        if (actual.Count == 0)
            return expected.Count == 0 ? FieldOutcome.Correct : FieldOutcome.Missed;

        var actualNames = actual.Select(p => NormalizeName(p.Value.Name)).ToList();
        var expectedNames = expected.Select(e => NormalizeName(e.Name)).ToList();

        // Every expected party must be found by name, and there must be no extra (junk) parties.
        var allFound = expectedNames.All(actualNames.Contains);
        return allFound && actualNames.Count == expectedNames.Count ? FieldOutcome.Correct : FieldOutcome.Wrong;
    }

    // " Sara  Holm. " -> "sara holm"
    private static string NormalizeName(string name) =>
        Regex.Replace(name.Trim().Trim('.', '"', '“', '”').ToLowerInvariant(), @"\s+", " ");
}
