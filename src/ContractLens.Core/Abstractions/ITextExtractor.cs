namespace ContractLens.Core.Abstractions;

/// <summary>Turns an uploaded file (PDF, DOCX) into plain text.</summary>
public interface ITextExtractor
{
    bool CanHandle(string fileName);
    Task<string> ExtractTextAsync(Stream file, CancellationToken ct = default);
}