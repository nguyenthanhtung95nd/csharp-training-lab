using Xunit;

public class ProductFinderTests
{
    [Fact]
    public void Throws_When_Products_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => ProductFinder.FindCheapestInCategory(
                null!,
                "Food"));
    }

    [Fact]
    public void Throws_When_Category_Is_Empty()
    {
        var products = new[]
        {
            new Product("Apple", "Food", 2)
        };

        Assert.Throws<ArgumentException>(
            () => ProductFinder.FindCheapestInCategory(
                products,
                ""));
    }

    [Fact]
    public void Returns_Null_When_Category_Not_Found()
    {
        var products = new[]
        {
            new Product("Apple", "Food", 2),
            new Product("TV", "Electronics", 500)
        };

        var result =
            ProductFinder.FindCheapestInCategory(
                products,
                "Books");

        Assert.Null(result);
    }

    [Fact]
    public void Returns_Cheapest_Product_In_Category()
    {
        var products = new[]
        {
            new Product("Apple", "Food", 2),
            new Product("Orange", "Food", 1.5m),
            new Product("Banana", "Food", 3)
        };

        var result =
            ProductFinder.FindCheapestInCategory(
                products,
                "Food");

        Assert.Equal("Orange", result!.Name);
    }

    [Fact]
    public void Ignores_Other_Categories()
    {
        var products = new[]
        {
            new Product("TV", "Electronics", 300),
            new Product("Laptop", "Electronics", 800),
            new Product("Apple", "Food", 2)
        };

        var result =
            ProductFinder.FindCheapestInCategory(
                products,
                "Electronics");

        Assert.Equal("TV", result!.Name);
    }
}