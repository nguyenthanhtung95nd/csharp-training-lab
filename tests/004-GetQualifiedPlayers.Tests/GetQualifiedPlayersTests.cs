using Xunit;

public class GetQualifiedPlayersTests
{
    [Fact]
    public void Returns_All_Qualified_Players()
    {
        var players = new Dictionary<string, int>
        {
            ["Alice"] = 75,
            ["Bob"] = 60,
            ["Charlie"] = 80
        };

        var result = GetQualifiedPlayers.Execute(players);

        Assert.Equal(
            new[] { "Alice", "Bob", "Charlie" },
            result);
    }

    [Fact]
    public void Ignores_Players_Below_50()
    {
        var players = new Dictionary<string, int>
        {
            ["Alice"] = 30,
            ["Bob"] = 55,
            ["Charlie"] = 40
        };

        var result = GetQualifiedPlayers.Execute(players);

        Assert.Equal(
            new[] { "Bob" },
            result);
    }

    [Fact]
    public void Stops_When_Score_Reaches_100()
    {
        var players = new Dictionary<string, int>
        {
            ["Alice"] = 60,
            ["Bob"] = 85,
            ["Charlie"] = 100,
            ["David"] = 90
        };

        var result = GetQualifiedPlayers.Execute(players);

        Assert.Equal(
            new[] { "Alice", "Bob" },
            result);
    }

    [Fact]
    public void Returns_Empty_When_First_Player_Has_100()
    {
        var players = new Dictionary<string, int>
        {
            ["Alice"] = 100,
            ["Bob"] = 90
        };

        var result = GetQualifiedPlayers.Execute(players);

        Assert.Empty(result);
    }

    [Fact]
    public void Returns_Empty_When_Input_Is_Empty()
    {
        var result = GetQualifiedPlayers.Execute(new());

        Assert.Empty(result);
    }
}