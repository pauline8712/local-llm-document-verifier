using System.ComponentModel;

namespace ContractLens.Infrastructure.Ai;

/// <summary>
/// Flat answer format for the LLM. The LLM copies text and points out the chunk;
/// C# parses and maps it to ContractSummary afterwards.
/// </summary>
public sealed record ContractExtraction(
    [property: Description("Avtalets parter med namn, roll och stycke.")]
    List<PartyExtraction> Parties,

    [property: Description("Datum då avtalet börjar gälla, ÅÅÅÅ-MM-DD. Inte underskriftsdatumet.")]
    string? StartDate,
    int? StartDateChunk,

    [property: Description("Datum då avtalet upphör, ÅÅÅÅ-MM-DD. Lämna tomt om avtalet löper tills vidare.")]
    string? EndDate,
    int? EndDateChunk,

    [property: Description("Pris, hyra, lön eller arvode. Kopiera texten ordagrant, med valuta och period.")]
    string? Price,
    int? PriceChunk,

    [property: Description("Uppsägningstid. Kopiera texten ordagrant.")]
    string? NoticePeriod,
    int? NoticePeriodChunk,

    [property: Description("Ansvarsbegränsning. Kopiera texten ordagrant.")]
    string? LiabilityLimit,
    int? LiabilityLimitChunk,

    [property: Description("Vite eller avgift vid avtalsbrott eller sen betalning. Kopiera texten ordagrant.")]
    string? Penalty,
    int? PenaltyChunk);

public sealed record PartyExtraction(string Name, string Role, int Chunk);