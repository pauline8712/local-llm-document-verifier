using ContractLens.Infrastructure.TextExtraction;

namespace ContractLens.Tests;

public class TextChunkerTests
{
    [Fact]
    public void Split_ParagraphsSeparatedByBlankLines_ReturnsNumberedChunks()
    {
        // Arrange
        var text = "Första stycket.\n\nAndra stycket.\n\nTredje stycket.";

        // Act
        var chunks = TextChunker.Split(text);

        // Assert
        Assert.Equal(3, chunks.Count);
        Assert.Equal(1, chunks[0].Id);
        Assert.Equal("Andra stycket.", chunks[1].Text);
        Assert.Equal(3, chunks[2].Id);
    }

    [Fact]
    public void Split_WindowsLineBreaksAndExtraBlankLines_IgnoresEmptyChunks()
    {
        var text = "Första stycket.\r\n\r\n\r\n\r\nAndra stycket.\r\n\r\n";

        var chunks = TextChunker.Split(text);

        Assert.Equal(2, chunks.Count);
        Assert.Equal("Andra stycket.", chunks[1].Text);
    }
}