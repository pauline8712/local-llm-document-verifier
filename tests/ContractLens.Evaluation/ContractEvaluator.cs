using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;

namespace ContractLens.Evaluation;

/// <summary>Compares the LLM result with the ground truth, field by field.</summary>
public static class ContractEvaluator
{
    public static Dictionary<string, FieldOutcome> Compare(ExpectedContract expected, ContractSummary actual) => new()
    {
        ["Parties"]        = CompareParties(expected.Parties, actual.Parties),
        ["StartDate"]      = Compare(expected.StartDate, actual.StartDate?.Value, exact: true),
        ["EndDate"]        = Compare(expected.EndDate, actual.EndDate?.Value, exact: true),
        ["Price"]          = Compare(expected.Price, actual.Price?.Value, exact: true),
        // Text fields: the wording varies ("tre månader" vs "3 månader"), so presence counts.
        ["NoticePeriod"]   = Compare(expected.NoticePeriod, actual.NoticePeriod?.Value, exact: false),
        ["LiabilityLimit"] = Compare(expected.LiabilityLimit, actual.LiabilityLimit?.Value, exact: false),
        ["Penalty"]        = Compare(expected.Penalty, actual.Penalty?.Value, exact: false),
    };

    private static FieldOutcome Compare(object? expected, object? actual, bool exact) =>
        (expected, actual) switch
        {
            (null, null) => FieldOutcome.Correct,
            (null, _)    => FieldOutcome.Hallucinated,
            (_, null)    => FieldOutcome.Missed,
            _ => !exact || expected.Equals(actual) ? FieldOutcome.Correct : FieldOutcome.Wrong
        };

    private static FieldOutcome CompareParties(List<ExpectedParty> expected, IReadOnlyList<Fact<Party>> actual)
    {
        if (actual.Count == 0)
            return expected.Count == 0 ? FieldOutcome.Correct : FieldOutcome.Missed;

        var names = actual.Select(p => p.Value.Name.ToLowerInvariant()).ToList();
        var allFound = expected.All(e => names.Any(n => n.Contains(e.Name.ToLowerInvariant())));
        return allFound ? FieldOutcome.Correct : FieldOutcome.Wrong;
    }
}