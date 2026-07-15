using System;
using System.Collections.Generic;
using Xunit;

public class TableFormatterTests
{
    [Fact]
    public void SingleProduct_ShouldFormatCorrectly()
    {
        var products = new List<Product>
        {
            new("Apple", 12, 2.50m)
        };

        var result = TableFormatter.FormatProductTable(products);

        Assert.Equal(
            $"{"Apple",-15}|{12,8}|{"$2.50",10}",
            result);
    }

    [Fact]
    public void MultipleProducts_ShouldBeSeparatedByNewLine()
    {
        var products = new List<Product>
        {
            new("Apple",12,2.50m),
            new("Banana",5,1.20m)
        };

        var result = TableFormatter.FormatProductTable(products);

        var lines = result.Split(Environment.NewLine);

        Assert.Equal(2, lines.Length);
    }

    [Fact]
    public void Name_ShouldBeLeftAligned()
    {
        var result = TableFormatter.FormatProductTable(
            new()
            {
                new("A",1,1m)
            });

        Assert.StartsWith("A", result);
    }

    [Fact]
    public void Quantity_ShouldBeRightAligned()
    {
        var result = TableFormatter.FormatProductTable(
            new()
            {
                new("Item",7,1m)
            });

        Assert.Contains($"|{7,8}|", result);
    }

    [Fact]
    public void Price_ShouldContainDollarSign()
    {
        var result = TableFormatter.FormatProductTable(
            new()
            {
                new("Item",1,12.34m)
            });

        Assert.EndsWith($"{ "$12.34",10 }", result);
    }

    [Fact]
    public void EmptyList_ShouldReturnEmptyString()
    {
        var result = TableFormatter.FormatProductTable(new());

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void NullProducts_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TableFormatter.FormatProductTable(null!));
    }
}