using ContractLens.Core.Documents; //eftersom documenttype ligger i en annan mapp.

namespace ContractLens.Core.Schemas;

/// <summary>Common contract for all document summaries (contracts, invoices, ...).</summary>
public interface IDocumentSummary
{
    DocumentType Type { get; }
}

//interface är ett löfte om vad en KLASS måste innehålla, men inte hur. Det här interfacet säger "Alla sammanfattningar måste kunna tala om vilken dokumenttyp de gäller"
