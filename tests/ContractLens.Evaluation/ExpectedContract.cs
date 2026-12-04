using ContractLens.Core.Extraction;

namespace ContractLens.Evaluation;

/// <summary>The ground truth for a contract, read from data/contracts/*.json.</summary>
public sealed record ExpectedContract(
    List<ExpectedParty> Parties,
    DateOnly? StartDate,
    DateOnly? EndDate,
    Money? Price,
    string? NoticePeriod,
    string? LiabilityLimit,
    string? Penalty);

public sealed record ExpectedParty(string Name, string Role);