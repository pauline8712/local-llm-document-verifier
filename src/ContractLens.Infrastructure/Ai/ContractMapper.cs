using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Parsing;
using ContractLens.Infrastructure.TextExtraction;

namespace ContractLens.Infrastructure.Ai;

/// <summary>
/// Maps the LLM quotes (ContractExtraction) to the domain model (ContractSummary).
/// C# parses each quote and finds which chunk it comes from.
/// </summary>
public static class ContractMapper
{
    public static ContractSummary ToSummary(ContractExtraction e, IReadOnlyList<DocumentChunk> chunks)
    {
        // Chunk 0 = the quote was not found in the document, so verification will flag it.
        int Locate(string? quote) => ChunkLocator.Find(quote, chunks) ?? 0;

        // If the quote has no period ("9 200 kronor"), read it from the chunk the quote came from
        Fact<Money>? PriceFact(string? quote)
        {
            var money = MoneyParser.Parse(quote);
            if (money is null) return null;

            var chunkId = Locate(quote);
            var chunk = chunks.FirstOrDefault(c => c.Id == chunkId);
            if (money.Period is null && chunk is not null)
                money = money with { Period = MoneyParser.PeriodIn(chunk.Text) };

            return new Fact<Money>(money, chunkId);
        }

        // First: turn "no value" answers (SAKNAS, "ingen uppgift" ...) into null,
        // so they never become facts.
        e = e with
        {
            Parties = (e.Parties ?? []).Where(p => !NoValue.Matches(p)).ToList(),
            StartDate = NoValue.Clean(e.StartDate),
            EndDate = NoValue.Clean(e.EndDate),
            Price = NoValue.Clean(e.Price),
            NoticePeriod = NoValue.Clean(e.NoticePeriod),
            LiabilityLimit = NoValue.Clean(e.LiabilityLimit),
            Penalty = NoValue.Clean(e.Penalty)
        };

        return new ContractSummary(
            Parties: (e.Parties ?? [])
                .Select(PartyParser.Parse)
                .OfType<Party>()
                .Select(p => new Fact<Party>(p, Locate(p.Name)))
                .ToList(),
            StartDate: DateFact(e.StartDate, Locate(e.StartDate)),
            EndDate: DateFact(e.EndDate, Locate(e.EndDate)),
            Price: PriceFact(e.Price),
            NoticePeriod: ToFact(e.NoticePeriod, Locate(e.NoticePeriod)),
            LiabilityLimit: ToFact(e.LiabilityLimit, Locate(e.LiabilityLimit)),
            Penalty: ToFact(e.Penalty, Locate(e.Penalty)));
    }

    private static Fact<T>? ToFact<T>(T? value, int chunk) where T : class =>
        value is null ? null : new Fact<T>(value, chunk);

    private static Fact<DateOnly>? DateFact(string? quote, int chunk) =>
        DateParser.Parse(quote) is { } date ? new Fact<DateOnly>(date, chunk) : null;
}
