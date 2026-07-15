using Xunit;

public class TicketTests
{
    [Fact]
    public void Equal_When_Both_Properties_Are_Equal()
    {
        var first = new Ticket(
            "Build Conference",
            new DateTime(2025, 5, 1));

        var second = new Ticket(
            "Build Conference",
            new DateTime(2025, 5, 1));

        Assert.Equal(first, second);
    }

    [Fact]
    public void Not_Equal_When_Name_Differs()
    {
        var first = new Ticket(
            "Build",
            new DateTime(2025, 5, 1));

        var second = new Ticket(
            "Ignite",
            new DateTime(2025, 5, 1));

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Not_Equal_When_Date_Differs()
    {
        var first = new Ticket(
            "Build",
            new DateTime(2025, 5, 1));

        var second = new Ticket(
            "Build",
            new DateTime(2026, 5, 1));

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equal_Objects_Should_Have_Same_HashCode()
    {
        var first = new Ticket(
            "Conference",
            new DateTime(2025, 8, 20));

        var second = new Ticket(
            "Conference",
            new DateTime(2025, 8, 20));

        Assert.Equal(
            first.GetHashCode(),
            second.GetHashCode());
    }

    [Fact]
    public void HashSet_Should_Remove_Duplicate_Tickets()
    {
        var tickets = new HashSet<Ticket>
        {
            new Ticket("Build", new DateTime(2025,5,1)),
            new Ticket("Build", new DateTime(2025,5,1))
        };

        Assert.Single(tickets);
    }
}