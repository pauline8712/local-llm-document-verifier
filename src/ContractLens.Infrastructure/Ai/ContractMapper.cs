using System.Globalization;
using ContractLens.Core.Extraction;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.Parsing;

namespace ContractLens.Infrastructure.Ai;

/// <summary>Maps the flat LLM answer (ContractExtraction) to the domain model (ContractSummary).</summary>
public static class ContractMapper
{
    public static ContractSummary ToSummary(ContractExtraction e) => new(
        Parties: (e.Parties ?? [])
            .Where(p => !string.IsNullOrWhiteSpace(p?.Name))
            .Select(p => new Fact<Party>(new Party(p.Name.Trim(), p.Role?.Trim() ?? ""), p.Chunk))
            .ToList(),
        StartDate: DateFact(e.StartDate, e.StartDateChunk),
        EndDate: DateFact(e.EndDate, e.EndDateChunk),
        Price: ToFact(MoneyParser.Parse(e.Price), e.PriceChunk),
        NoticePeriod: ToFact(Clean(e.NoticePeriod), e.NoticePeriodChunk),
        LiabilityLimit: ToFact(Clean(e.LiabilityLimit), e.LiabilityLimitChunk),
        Penalty: ToFact(Clean(e.Penalty), e.PenaltyChunk));

    // A value without a chunk gets chunk 0, so verification later flags it as unsupported.
    private static Fact<T>? ToFact<T>(T? value, int? chunk) where T : class =>
        value is null ? null : new Fact<T>(value, chunk ?? 0);

    private static Fact<DateOnly>? DateFact(string? text, int? chunk) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? new Fact<DateOnly>(date, chunk ?? 0)
            : null;

    private static string? Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}