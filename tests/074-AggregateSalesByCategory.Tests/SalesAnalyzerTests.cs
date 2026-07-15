using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class SalesAnalyzerTests
{
    [Fact]
    public void SingleCategory_ShouldCalculateStatistics()
    {
        var sales = new[]
        {
            new Sale("Books", 10),
            new Sale("Books", 20),
            new Sale("Books", 30)
        };

        var result = SalesAnalyzer.GetCategoryStatistics(sales);

        Assert.Single(result);

        Assert.Equal("Books", result[0].Category);
        Assert.Equal(60m, result[0].TotalSales);
        Assert.Equal(3, result[0].SaleCount);
        Assert.Equal(20m, result[0].AverageSale);
    }

    [Fact]
    public void MultipleCategories_ShouldBeOrderedAlphabetically()
    {
        var sales = new[]
        {
            new Sale("Food", 20),
            new Sale("Books", 10),
            new Sale("Electronics", 50),
            new Sale("Books", 30)
        };

        var result = SalesAnalyzer.GetCategoryStatistics(sales);

        Assert.Equal(
            new[] { "Books", "Electronics", "Food" },
            result.Select(x => x.Category));
    }

    [Fact]
    public void ShouldCalculateCorrectTotals()
    {
        var sales = new[]
        {
            new Sale("Food", 15),
            new Sale("Food", 25),
            new Sale("Food", 60)
        };

        var stat = SalesAnalyzer.GetCategoryStatistics(sales).Single();

        Assert.Equal(100m, stat.TotalSales);
        Assert.Equal(3, stat.SaleCount);
        Assert.Equal(100m / 3m, stat.AverageSale);
    }

    [Fact]
    public void EmptyInput_ShouldReturnEmptyList()
    {
        var result = SalesAnalyzer.GetCategoryStatistics(
            Array.Empty<Sale>());

        Assert.Empty(result);
    }

    [Fact]
    public void Null_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            SalesAnalyzer.GetCategoryStatistics(null!));
    }

    [Fact]
    public void DecimalAmounts_ShouldBeHandledCorrectly()
    {
        var sales = new[]
        {
            new Sale("Fruit", 10.5m),
            new Sale("Fruit", 20.5m)
        };

        var stat = SalesAnalyzer.GetCategoryStatistics(sales).Single();

        Assert.Equal(31m, stat.TotalSales);
        Assert.Equal(15.5m, stat.AverageSale);
    }

    [Fact]
    public void DuplicateCategories_ShouldBeMerged()
    {
        var sales = new[]
        {
            new Sale("A", 1),
            new Sale("B", 2),
            new Sale("A", 3),
            new Sale("B", 4),
            new Sale("A", 6)
        };

        var result = SalesAnalyzer.GetCategoryStatistics(sales);

        Assert.Equal(2, result.Count);

        var a = result.Single(x => x.Category == "A");
        Assert.Equal(10m, a.TotalSales);
        Assert.Equal(3, a.SaleCount);

        var b = result.Single(x => x.Category == "B");
        Assert.Equal(6m, b.TotalSales);
        Assert.Equal(2, b.SaleCount);
    }
}