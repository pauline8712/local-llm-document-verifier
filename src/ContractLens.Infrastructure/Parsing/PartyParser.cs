using System.Text.RegularExpressions;
using ContractLens.Core.Schemas;

namespace ContractLens.Infrastructure.Parsing;

/// <summary>Turns text like "Sara Holm (hyresgäst)" into a Party.</summary>
public static class PartyParser
{
    private static readonly Regex NameAndRole = new(@"^\s*(?<name>.+?)\s*\((?<role>[^)]+)\)\s*$");

    public static Party? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var match = NameAndRole.Match(text);
        if (!match.Success) return new Party(text.Trim(), "");

        var role = match.Groups["role"].Value.Trim().Trim('"', '“', '”');
        return new Party(match.Groups["name"].Value.Trim(), role);
    }
}