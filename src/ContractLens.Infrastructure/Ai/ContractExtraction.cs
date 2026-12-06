using System.ComponentModel;

namespace ContractLens.Infrastructure.Ai;

/// <summary>
/// Flat answer format for the LLM. The LLM only quotes text from the document;
/// C# finds the chunk, parses the values and maps them to ContractSummary.
/// </summary>
public sealed record ContractExtraction(
    [property: Description("Avtalets parter som 'Namn (roll)', t.ex. 'Sara Holm (hyresgäst)'. Bara namnet på personen eller företaget, inga paragrafnummer.")]
    List<string> Parties,

    [property: Description("Citat: datumet då avtalet börjar gälla, t.ex. '1 februari 2027'. Inte underskriftsdatumet.")]
    string? StartDate,

    [property: Description("Citat: datumet då avtalet upphör. Lämna tomt om avtalet löper tills vidare.")]
    string? EndDate,

    [property: Description("Citat: pris, hyra, lön eller arvode med belopp, valuta och period, t.ex. '9 200 kronor per månad'.")]
    string? Price,

    [property: Description("Citat: uppsägningstiden.")]
    string? NoticePeriod,

    [property: Description("Citat: ansvarsbegränsningen.")]
    string? LiabilityLimit,

    [property: Description("Citat: vite eller avgift vid avtalsbrott eller sen betalning.")]
    string? Penalty);
