using Xunit;

public class UpdateHighestScoreTests
{
    [Fact]
    public void Does_Nothing_When_Player_Is_Null()
    {
        UpdateHighestScore.Execute(null, 100);
    }

    [Fact]
    public void Does_Nothing_When_Statistics_Is_Null()
    {
        var player = new Player();

        UpdateHighestScore.Execute(player, 100);

        Assert.Null(player.Statistics);
    }

    [Fact]
    public void Sets_HighestScore_When_Null()
    {
        var player = new Player
        {
            Statistics = new PlayerStatistics()
        };

        UpdateHighestScore.Execute(player, 100);

        Assert.Equal(100, player.Statistics.HighestScore);
    }

    [Fact]
    public void Updates_HighestScore_When_NewScore_Is_Higher()
    {
        var player = new Player
        {
            Statistics = new PlayerStatistics
            {
                HighestScore = 80
            }
        };

        UpdateHighestScore.Execute(player, 100);

        Assert.Equal(100, player.Statistics.HighestScore);
    }

    [Fact]
    public void Does_Not_Update_When_NewScore_Is_Lower()
    {
        var player = new Player
        {
            Statistics = new PlayerStatistics
            {
                HighestScore = 120
            }
        };

        UpdateHighestScore.Execute(player, 100);

        Assert.Equal(120, player.Statistics.HighestScore);
    }
}