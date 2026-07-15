using Xunit;

public class MergerTests
{
    [Fact]
    public void Merge_Same_Length_Lists()
    {
        var names = new List<string> { "John", "Alice" };
        var scores = new List<int> { 90, 80 };

        var result =
            Merger.MergeNamesAndScores(names, scores);

        Assert.Equal(2, result.Count);

        Assert.Equal("John", result[0].Key);
        Assert.Equal(90, result[0].Value);

        Assert.Equal("Alice", result[1].Key);
        Assert.Equal(80, result[1].Value);
    }

    [Fact]
    public void Missing_Name_Uses_Default()
    {
        var names = new List<string> { "John" };
        var scores = new List<int> { 90, 80 };

        var result =
            Merger.MergeNamesAndScores(names, scores);

        Assert.Null(result[1].Key);
        Assert.Equal(80, result[1].Value);
    }

    [Fact]
    public void Missing_Score_Uses_Default()
    {
        var names = new List<string> { "John", "Alice" };
        var scores = new List<int> { 90 };

        var result =
            Merger.MergeNamesAndScores(names, scores);

        Assert.Equal("Alice", result[1].Key);
        Assert.Equal(0, result[1].Value);
    }

    [Fact]
    public void Both_Lists_Empty()
    {
        var result =
            Merger.MergeNamesAndScores(
                new(),
                new());

        Assert.Empty(result);
    }

    [Fact]
    public void Result_Length_Equals_Longer_List()
    {
        var names = new List<string>
        {
            "A",
            "B",
            "C"
        };

        var scores = new List<int>
        {
            1
        };

        var result =
            Merger.MergeNamesAndScores(names, scores);

        Assert.Equal(3, result.Count);
    }
}