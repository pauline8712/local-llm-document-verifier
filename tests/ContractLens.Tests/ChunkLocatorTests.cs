using ContractLens.Core.Documents;
using ContractLens.Infrastructure.TextExtraction;

namespace ContractLens.Tests;

public class ChunkLocatorTests
{
    private static readonly List<DocumentChunk> Chunks =
    [
        new(1, "HYRESAVTAL"),
        new(2, "§1 Parter\nDetta avtal har ingåtts mellan Lindgårdens Fastigheter AB (hyresvärd) och Sara Holm (hyresgäst)."),
        new(3, "§5 Uppsägning\nUppsägningstiden är tre månader för båda parter.")
    ];

    [Fact]
    public void Find_QuoteInChunk_ReturnsChunkId()
    {
        Assert.Equal(3, ChunkLocator.Find("tre månader", Chunks));
    }

    [Fact]
    public void Find_DifferentCaseAndSpacing_StillFindsChunk()
    {
        Assert.Equal(2, ChunkLocator.Find("Sara  HOLM", Chunks));
    }

    [Fact]
    public void Find_QuoteNotInDocument_ReturnsNull()
    {
        Assert.Null(ChunkLocator.Find("sex månader", Chunks));
    }

    [Fact]
    public void Find_EmptyQuote_ReturnsNull()
    {
        Assert.Null(ChunkLocator.Find(null, Chunks));
    }
}