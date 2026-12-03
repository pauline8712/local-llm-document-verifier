using ContractLens.Core.Abstractions;

namespace ContractLens.Infrastructure.TextExtraction;

/// <summary>Reads plain .txt files.</summary>
public sealed class PlainTextExtractor : ITextExtractor
{
    //CanHandle svarar om det är en txt.fil 
    public bool CanHandle(string fileName) =>
        Path.GetExtension(fileName).Equals(".txt", StringComparison.OrdinalIgnoreCase);

    //ExtractTextAsync läser hela filen till en text.
    public async Task<string> ExtractTextAsync(Stream file, CancellationToken ct = default)
    {
        using var reader = new StreamReader(file);
        return await reader.ReadToEndAsync(ct);
    }
} //Klassen uppfyller löftet ITextExtractor från Core. 