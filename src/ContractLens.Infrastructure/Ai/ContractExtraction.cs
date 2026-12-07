using System.ComponentModel;

namespace ContractLens.Infrastructure.Ai;

/// <summary>
/// Flat answer format for the LLM. The LLM only quotes text from the document;
/// C# finds the chunk, parses the values and maps them to ContractSummary.
/// Every field has a clear definition, an example, what it is NOT, and the escape word SAKNAS.
/// </summary>
public sealed record ContractExtraction(
    [property: Description(
        "Varje part i avtalet som 'Namn (roll)', t.ex. 'Sara Holm (hyresgäst)'. " +
        "Roll är t.ex. hyresvärd, hyresgäst, arbetsgivare, arbetstagare, konsult eller kund. " +
        "Bara namnet på personen eller företaget, inte hela meningen och inga paragrafnummer.")]
    List<string> Parties,

    [property: Description(
        "Citat: datumet då avtalet, anställningen eller uppdraget börjar gälla, t.ex. '1 februari 2027'. " +
        "Inte datumet för underskriften. " +
        "Skriv SAKNAS om det inte står i texten.")]
    string? StartDate,

    [property: Description(
        "Citat: datumet då avtalet upphör eller uppdraget avslutas, t.ex. '30 september 2027'. " +
        "Inte slutet på en provanställning. " +
        "Skriv SAKNAS om avtalet löper tills vidare eller om inget slutdatum står i texten.")]
    string? EndDate,

    [property: Description(
        "Citat: den återkommande ersättningen, alltså hyra, lön eller arvode, med belopp och period, " +
        "t.ex. '9 200 kronor per månad', 'Månadslönen är 42 000 kronor' eller '950 kronor per timme'. " +
        "Ta med orden som visar perioden. " +
        "Inte avgifter, viten eller ansvarsbelopp. " +
        "Skriv SAKNAS om det inte står i texten.")]
    string? Price,

    [property: Description(
        "Citat: hur lång tid i förväg avtalet måste sägas upp, t.ex. 'tre månader' eller '30 dagars skriftligt varsel'. " +
        "Inte provanställningens längd. " +
        "Skriv SAKNAS om det inte står i texten.")]
    string? NoticePeriod,

    [property: Description(
        "Citat: det högsta belopp en part kan bli skyldig att betala i skadestånd, " +
        "t.ex. 'ansvar är begränsat till 200 000 kronor'. " +
        "Inte påminnelseavgifter, viten, hyra eller lön. " +
        "Skriv SAKNAS om det inte står i texten.")]
    string? LiabilityLimit,

    [property: Description(
        "Citat: vite eller avgift som ska betalas när en part bryter mot avtalet eller betalar för sent, " +
        "t.ex. 'påminnelseavgift om 60 kronor' eller 'vite med 2 000 kronor per påbörjad vecka'. " +
        "Inte ansvarsbegränsning och inte ordinarie hyra eller lön. " +
        "Skriv SAKNAS om det inte står i texten.")]
    string? Penalty);
