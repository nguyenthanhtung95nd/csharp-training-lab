using Xunit;

public class NestedListFlattenerTests
{
    [Fact]
    public void Throws_When_List_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => NestedListFlattener.FlattenList(null!));
    }

    [Fact]
    public void Returns_Empty_When_Outer_List_Is_Empty()
    {
        var result =
            NestedListFlattener.FlattenList(new());

        Assert.Empty(result);
    }

    [Fact]
    public void Flattens_Nested_List()
    {
        var nested =
            new List<List<int>>
            {
                new() { 1, 2 },
                new() { 3 },
                new() { 4, 5, 6 }
            };

        var result =
            NestedListFlattener.FlattenList(nested);

        Assert.Equal(
            new[] { 1, 2, 3, 4, 5, 6 },
            result);
    }

    [Fact]
    public void Ignores_Empty_Inner_Lists()
    {
        var nested =
            new List<List<int>>
            {
                new(),
                new() { 1 },
                new(),
                new() { 2, 3 }
            };

        var result =
            NestedListFlattener.FlattenList(nested);

        Assert.Equal(
            new[] { 1, 2, 3 },
            result);
    }

    [Fact]
    public void Preserves_Order()
    {
        var nested =
            new List<List<int>>
            {
                new() { 5, 4 },
                new() { 3 },
                new() { 2, 1 }
            };

        var result =
            NestedListFlattener.FlattenList(nested);

        Assert.Equal(
            new[] { 5, 4, 3, 2, 1 },
            result);
    }
}