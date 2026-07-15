using Xunit;

public class TypeReporterTests
{
    [Fact]
    public void DescribeProperties_ShouldReturnAllPublicProperties()
    {
        var result = TypeReporter.DescribeProperties(typeof(Person));

        var expected =
            $"Name: {typeof(string)}{Environment.NewLine}" +
            $"Age: {typeof(int)}";

        Assert.Equal(expected, result);
    }

    [Fact]
    public void DescribeProperties_ShouldReturnEmptyString_WhenTypeHasNoProperties()
    {
        var result = TypeReporter.DescribeProperties(typeof(Empty));

        Assert.Equal(string.Empty, result);
    }

    private class Empty
    {
    }
}