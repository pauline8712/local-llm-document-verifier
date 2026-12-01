namespace ContractLens.Core.Documents;

public sealed class SourceDocument
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string FileName { get; init; }
    public required DocumentType Type { get; init; }
    public required IReadOnlyList<DocumentChunk> Chunks { get; init; }
    public DateTimeOffset UploadedAt { get; init; } = DateTimeOffset.UtcNow;

    public DocumentChunk? GetChunk(int id) => Chunks.FirstOrDefault(c => c.Id == id);
}