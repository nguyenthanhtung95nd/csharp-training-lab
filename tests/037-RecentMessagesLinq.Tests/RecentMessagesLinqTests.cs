using System;
using System.Linq;
using Xunit;

public class RecentMessagesLinqTests
{
    [Fact]
    public void Throws_When_Messages_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            RecentMessagesLinq.GetRecentMessages(null!).ToList());
    }

    [Fact]
    public void Returns_Empty_When_No_Messages()
    {
        var result =
            RecentMessagesLinq.GetRecentMessages(
                Array.Empty<Message>());

        Assert.Empty(result);
    }

    [Fact]
    public void Sorts_From_Newest_To_Oldest()
    {
        var messages = new[]
        {
            new Message(
                "Old",
                new DateTime(2024,1,1,8,0,0)),

            new Message(
                "Newest",
                new DateTime(2024,1,3,8,0,0)),

            new Message(
                "Middle",
                new DateTime(2024,1,2,8,0,0))
        };

        var result =
            RecentMessagesLinq.GetRecentMessages(messages)
                .ToList();

        Assert.Equal(3, result.Count);

        Assert.Contains("Newest", result[0]);
        Assert.Contains("Middle", result[1]);
        Assert.Contains("Old", result[2]);
    }

    [Fact]
    public void Formats_Message_Correctly()
    {
        var messages = new[]
        {
            new Message(
                "Hello",
                new DateTime(2025,5,20,14,30,45))
        };

        var result =
            RecentMessagesLinq.GetRecentMessages(messages)
                .Single();

        Assert.Equal(
            "2025-05-20 14:30:45 - Hello",
            result);
    }

    [Fact]
    public void Handles_Multiple_Messages_With_Same_Time()
    {
        var time = new DateTime(2025,1,1);

        var messages = new[]
        {
            new Message("A", time),
            new Message("B", time)
        };

        var result =
            RecentMessagesLinq.GetRecentMessages(messages)
                .ToList();

        Assert.Equal(2, result.Count);
    }
}