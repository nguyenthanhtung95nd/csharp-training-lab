using Xunit;

public class MaxLengthAttributeTests
{
    [Fact]
    public void Constructor_Should_Set_Length()
    {
        var attribute = new MaxLengthAttribute(50);

        Assert.Equal(50, attribute.Length);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_Should_Throw_When_Length_Is_Not_Positive(int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new MaxLengthAttribute(length));
    }

    [Fact]
    public void Attribute_Should_Be_Applicable_To_Properties_Only()
    {
        var usage = (AttributeUsageAttribute)Attribute.GetCustomAttribute(
            typeof(MaxLengthAttribute),
            typeof(AttributeUsageAttribute))!;

        Assert.Equal(AttributeTargets.Property, usage.ValidOn);
    }
}