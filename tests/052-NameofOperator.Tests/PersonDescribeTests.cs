using Xunit;

public class PersonDescribeTests
{
    [Fact]
    public void Describe_Returns_Expected_Format()
    {
        var person = new Person("John", 30);

        var result = person.Describe();

        Assert.Equal(
            "This is a Person with the following properties: Name = John, Age = 30.",
            result);
    }

    [Fact]
    public void Describe_Contains_Name_Value()
    {
        var person = new Person("Alice", 25);

        var result = person.Describe();

        Assert.Contains("Alice", result);
    }

    [Fact]
    public void Describe_Contains_Age_Value()
    {
        var person = new Person("Bob", 42);

        var result = person.Describe();

        Assert.Contains("42", result);
    }

    [Fact]
    public void Describe_Starts_With_Type_Name()
    {
        var person = new Person("John", 30);

        var result = person.Describe();

        Assert.StartsWith(
            "This is a Person",
            result);
    }

    [Fact]
    public void Describe_Contains_Property_Names()
    {
        var person = new Person("Jane", 18);

        var result = person.Describe();

        Assert.Contains("Name =", result);
        Assert.Contains("Age =", result);
    }
}