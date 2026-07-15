using Xunit;

public class OrderQueriesTests
{
    [Fact]
    public void JoinOrdersWithCustomers_ShouldReturnMatchingOrders()
    {
        var orders = new List<Order>
        {
            new(1, 100, 250),
            new(2, 101, 300),
            new(3, 999, 150)
        };

        var customers = new List<Customer>
        {
            new(100, "Alice"),
            new(101, "Bob")
        };

        var result = OrderQueries.JoinOrdersWithCustomers(
            orders,
            customers);

        Assert.Equal(2, result.Count);

        Assert.Contains((1, 100, "Alice"), result);
        Assert.Contains((2, 101, "Bob"), result);
    }

    [Fact]
    public void JoinOrdersWithCustomers_ShouldReturnEmpty_WhenNoMatches()
    {
        var orders = new List<Order>
        {
            new(1, 100, 200)
        };

        var customers = new List<Customer>
        {
            new(200, "Alice")
        };

        var result = OrderQueries.JoinOrdersWithCustomers(
            orders,
            customers);

        Assert.Empty(result);
    }

    [Fact]
    public void JoinOrdersWithCustomers_ShouldReturnEmpty_WhenOrdersAreEmpty()
    {
        var result = OrderQueries.JoinOrdersWithCustomers(
            new List<Order>(),
            new List<Customer>
            {
                new(1, "Alice")
            });

        Assert.Empty(result);
    }

    [Fact]
    public void JoinOrdersWithCustomers_ShouldThrow_WhenOrdersIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            OrderQueries.JoinOrdersWithCustomers(
                null!,
                new List<Customer>()));
    }

    [Fact]
    public void JoinOrdersWithCustomers_ShouldThrow_WhenCustomersIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            OrderQueries.JoinOrdersWithCustomers(
                new List<Order>(),
                null!));
    }
}