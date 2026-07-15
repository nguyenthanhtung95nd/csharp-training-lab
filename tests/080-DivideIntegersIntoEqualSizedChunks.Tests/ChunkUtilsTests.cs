using System;
using System.Linq;
using Xunit;

public class ChunkUtilsTests
{
    [Fact]
    public void EvenDivision_ShouldReturnAllChunks()
    {
        var result = ChunkUtils.GetFullChunks(
            new[] { 1, 2, 3, 4, 5, 6 },
            2);

        Assert.Equal(3, result.Count);
        Assert.Equal(new[] { 1, 2 }, result[0]);
        Assert.Equal(new[] { 3, 4 }, result[1]);
        Assert.Equal(new[] { 5, 6 }, result[2]);
    }

    [Fact]
    public void IncompleteLastChunk_ShouldBeIgnored()
    {
        var result = ChunkUtils.GetFullChunks(
            new[] { 1, 2, 3, 4, 5 },
            2);

        Assert.Equal(2, result.Count);
        Assert.Equal(new[] { 1, 2 }, result[0]);
        Assert.Equal(new[] { 3, 4 }, result[1]);
    }

    [Fact]
    public void ChunkSizeLargerThanArray_ShouldReturnEmptyList()
    {
        var result = ChunkUtils.GetFullChunks(
            new[] { 1, 2, 3 },
            5);

        Assert.Empty(result);
    }

    [Fact]
    public void ChunkSizeEqualsArrayLength_ShouldReturnSingleChunk()
    {
        var result = ChunkUtils.GetFullChunks(
            new[] { 1, 2, 3 },
            3);

        Assert.Single(result);
        Assert.Equal(new[] { 1, 2, 3 }, result[0]);
    }

    [Fact]
    public void EmptyArray_ShouldReturnEmptyList()
    {
        var result = ChunkUtils.GetFullChunks(
            Array.Empty<int>(),
            2);

        Assert.Empty(result);
    }

    [Fact]
    public void NullInput_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ChunkUtils.GetFullChunks(null!, 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidChunkSize_ShouldThrow(int chunkSize)
    {
        Assert.Throws<ArgumentException>(() =>
            ChunkUtils.GetFullChunks(
                new[] { 1, 2, 3 },
                chunkSize));
    }
}