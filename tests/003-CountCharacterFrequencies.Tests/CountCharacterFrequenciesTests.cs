using Xunit;

public class CountCharacterFrequenciesTests
{
    [Fact]
    public void Counts_All_Characters()
    {
        var result = CountCharacterFrequencies.Execute("Hello!");

        Assert.Equal(1, result['H']);
        Assert.Equal(1, result['e']);
        Assert.Equal(2, result['l']);
        Assert.Equal(1, result['o']);
        Assert.Equal(1, result['!']);
    }

    [Fact]
    public void Is_Case_Sensitive()
    {
        var result = CountCharacterFrequencies.Execute("Aa");

        Assert.Equal(1, result['A']);
        Assert.Equal(1, result['a']);
    }

    [Fact]
    public void Counts_Spaces()
    {
        var result = CountCharacterFrequencies.Execute("A A");

        Assert.Equal(2, result['A']);
        Assert.Equal(1, result[' ']);
    }

    [Fact]
    public void Returns_Empty_Dictionary_For_Empty_String()
    {
        var result = CountCharacterFrequencies.Execute(string.Empty);

        Assert.Empty(result);
    }
}