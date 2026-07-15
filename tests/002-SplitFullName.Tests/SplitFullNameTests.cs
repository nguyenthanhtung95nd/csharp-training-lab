using Xunit;

public class SplitFullNameTests
{
    [Fact]
    public void Returns_First_And_Last_Name()
    {
        var result = SplitFullName.Execute("Ada Lovelace");

        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("Lovelace", result.LastName);
    }

    [Fact]
    public void Returns_First_And_Last_Name_For_Another_Person()
    {
        var result = SplitFullName.Execute("Tony Stark");

        Assert.Equal("Tony", result.FirstName);
        Assert.Equal("Stark", result.LastName);
    }
}