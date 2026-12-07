namespace ContractLens.Infrastructure.Parsing;

/// <summary>Recognises LLM answers that mean "no value", like SAKNAS or "ingen uppgift".</summary>
public static class NoValue
{
    private static readonly string[] Phrases =
        ["saknas", "ingen uppgift", "ingen", "inget", "ej angiv", "inte angiv", "framgår inte", "n/a", "null", "-"];

    public static bool Matches(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return true;
        var t = text.Trim().TrimEnd('.').ToLowerInvariant();
        return Phrases.Any(p => t == p || t.StartsWith(p + " "));
    }

    public static string? Clean(string? text) => Matches(text) ? null : text!.Trim();
}
