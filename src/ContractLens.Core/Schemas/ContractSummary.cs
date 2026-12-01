using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;

namespace ContractLens.Core.Schemas;

/// <summary>The facts the LLM should extract from a contract.</summary>
public sealed record ContractSummary(
    IReadOnlyList<Fact<Party>> Parties,
    Fact<DateOnly>? StartDate,
    Fact<DateOnly>? EndDate,
    Fact<Money>? Price,
    Fact<string>? NoticePeriod,
    Fact<string>? LiabilityLimit,
    Fact<string>? Penalty) : IDocumentSummary
{
    public DocumentType Type => DocumentType.Contract;
}

//Varje fält är en uppgift (en fact) med en källa och en stämpel. Det vill säga vart den kommer ifrån och om den har kontrollerats. (verificationstatus). Med källor så är det documentchunk och fact.cs. 

//För avtal