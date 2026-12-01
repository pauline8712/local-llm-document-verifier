using ContractLens.Core.Documents;
using ContractLens.Core.Extraction;

namespace ContractLens.Core.Schemas;

/// <summary>The facts the LLM should extract from an invoice.</summary>
public sealed record InvoiceSummary(
    Fact<string>? Supplier,
    Fact<string>? InvoiceNumber,
    Fact<DateOnly>? InvoiceDate,
    Fact<DateOnly>? DueDate,
    Fact<Money>? TotalAmount,
    Fact<Money>? Vat,
    Fact<string>? PaymentReference) : IDocumentSummary
{
    public DocumentType Type => DocumentType.Invoice;
}

//För fakturor