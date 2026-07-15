using Xunit;

public class FakeRandom : IRandom
{
    private readonly Queue<int> _values;

    public FakeRandom(params int[] values)
    {
        _values = new Queue<int>(values);
    }

    public int Next(int maxValue)
    {
        return _values.Dequeue();
    }
}

public class DiscountCodeGeneratorTests
{
    [Fact]
    public void Generates_Code_With_Expected_Length()
    {
        var random = new FakeRandom(0, 1, 2, 3, 4);

        var generator = new DiscountCodeGenerator(random);

        var result = generator.GenerateDiscountCode(5);

        Assert.Equal(5, result.Length);
    }

    [Fact]
    public void Generates_Expected_Code()
    {
        var random = new FakeRandom(0, 1, 2, 26, 27);

        var generator = new DiscountCodeGenerator(random);

        var result = generator.GenerateDiscountCode(5);

        Assert.Equal("ABC01", result);
    }

    [Fact]
    public void Returns_Empty_String_When_Length_Is_Zero()
    {
        var generator =
            new DiscountCodeGenerator(new FakeRandom());

        Assert.Equal(
            string.Empty,
            generator.GenerateDiscountCode(0));
    }
}