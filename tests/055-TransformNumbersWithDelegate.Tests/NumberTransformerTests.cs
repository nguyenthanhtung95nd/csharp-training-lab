using Xunit;

public class NumberTransformerTests
{
    [Fact]
    public void Should_Double_All_Numbers()
    {
        var input = new List<float> { 1, 2, 3 };

        var result = NumberTransformer.TransformNumbers(
            input,
            x => x * 2);

        Assert.Equal(new List<float> { 2, 4, 6 }, result);
    }

    [Fact]
    public void Should_Square_All_Numbers()
    {
        var input = new List<float> { 2, 3, 4 };

        var result = NumberTransformer.TransformNumbers(
            input,
            x => x * x);

        Assert.Equal(new List<float> { 4, 9, 16 }, result);
    }

    [Fact]
    public void Should_Not_Modify_Original_List()
    {
        var input = new List<float> { 1, 2, 3 };

        NumberTransformer.TransformNumbers(input, x => x + 1);

        Assert.Equal(new List<float> { 1, 2, 3 }, input);
    }

    [Fact]
    public void Should_Return_Empty_List_When_Input_Is_Empty()
    {
        var input = new List<float>();

        var result = NumberTransformer.TransformNumbers(
            input,
            x => x * 10);

        Assert.Empty(result);
    }
}