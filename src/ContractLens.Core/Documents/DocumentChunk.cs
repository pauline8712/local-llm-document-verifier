namespace ContractLens.Core.Documents;

/// <summary>A numbered piece of the document text. The id lets every extracted fact point back to its source.</summary>
public sealed record DocumentChunk(int Id, string Text);