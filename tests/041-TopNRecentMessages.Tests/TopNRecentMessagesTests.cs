using Xunit;

public class TopNRecentMessagesTests
{
    [Fact]
    public void Throws_When_Messages_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TopNRecentMessages.GetTopNRecentMessages(null!, 1));
    }

    [Fact]
    public void Throws_When_N_Is_Negative()
    {
        var messages = Array.Empty<Message>();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TopNRecentMessages.GetTopNRecentMessages(messages, -1));
    }

    [Fact]
    public void Returns_Empty_When_No_Today_Messages()
    {
        var yesterday = DateTime.Today.AddDays(-1);

        var messages = new[]
        {
            new Message("Old", yesterday)
        };

        var result =
            TopNRecentMessages.GetTopNRecentMessages(messages, 5);

        Assert.Empty(result);
    }

    [Fact]
    public void Returns_First_N_Today_Messages()
    {
        var today = DateTime.Today;

        var messages = new[]
        {
            new Message("A", today.AddHours(10)),
            new Message("B", today.AddHours(9)),
            new Message("C", today.AddHours(8))
        };

        var result =
            TopNRecentMessages.GetTopNRecentMessages(messages, 2);

        Assert.Equal(
            new[] { "A", "B" },
            result.Select(x => x.Content));
    }

    [Fact]
    public void Ignores_Older_Messages()
    {
        var today = DateTime.Today;
        var yesterday = today.AddDays(-1);

        var messages = new[]
        {
            new Message("A", today.AddHours(10)),
            new Message("B", today.AddHours(9)),
            new Message("Old", yesterday)
        };

        var result =
            TopNRecentMessages.GetTopNRecentMessages(messages, 10);

        Assert.Equal(
            new[] { "A", "B" },
            result.Select(x => x.Content));
    }

    [Fact]
    public void Returns_All_Today_Messages_When_N_Is_Larger()
    {
        var today = DateTime.Today;

        var messages = new[]
        {
            new Message("A", today.AddHours(10)),
            new Message("B", today.AddHours(9))
        };

        var result =
            TopNRecentMessages.GetTopNRecentMessages(messages, 10);

        Assert.Equal(
            2,
            result.Count());
    }
}