using Xunit;

public class AbstractShapesTests
{
    [Fact]
    public void Circle_Should_Calculate_Area()
    {
        var circle = new Circle(2);

        Assert.Equal(
            Math.PI * 4,
            circle.CalculateArea(),
            5);
    }

    [Fact]
    public void Circle_Should_Calculate_Perimeter()
    {
        var circle = new Circle(2);

        Assert.Equal(
            2 * Math.PI * 2,
            circle.CalculatePerimeter(),
            5);
    }

    [Fact]
    public void Rectangle_Should_Calculate_Area()
    {
        var rectangle = new Rectangle(3, 4);

        Assert.Equal(
            12,
            rectangle.CalculateArea());
    }

    [Fact]
    public void Rectangle_Should_Calculate_Perimeter()
    {
        var rectangle = new Rectangle(3, 4);

        Assert.Equal(
            14,
            rectangle.CalculatePerimeter());
    }

    [Fact]
    public void Circle_Should_Throw_When_Radius_Is_Invalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Circle(0));
    }

    [Fact]
    public void Rectangle_Should_Throw_When_Width_Is_Invalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Rectangle(0, 4));
    }

    [Fact]
    public void Rectangle_Should_Throw_When_Height_Is_Invalid()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Rectangle(4, 0));
    }
}