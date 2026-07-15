using Xunit;

public class RegisterUserTests
{
    [Fact]
    public void Returns_True_For_Valid_User()
    {
        var result = RegisterUser.Execute(
            "Tony",
            "Password123",
            30,
            "tony@example.com");

        Assert.True(result);
    }

    [Fact]
    public void Throws_When_Username_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(() =>
            RegisterUser.Execute(
                null,
                "Password123",
                30,
                "tony@example.com"));
    }

    [Fact]
    public void Throws_When_Username_Is_Empty()
    {
        Assert.Throws<ArgumentException>(() =>
            RegisterUser.Execute(
                "",
                "Password123",
                30,
                "tony@example.com"));
    }

    [Fact]
    public void Throws_When_Password_Is_Too_Short()
    {
        Assert.Throws<ArgumentException>(() =>
            RegisterUser.Execute(
                "Tony",
                "1234567",
                30,
                "tony@example.com"));
    }

    [Theory]
    [InlineData(17)]
    [InlineData(121)]
    public void Throws_When_Age_Is_Out_Of_Range(int age)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RegisterUser.Execute(
                "Tony",
                "Password123",
                age,
                "tony@example.com"));
    }

    [Fact]
    public void Throws_When_Email_Is_Invalid()
    {
        Assert.Throws<ArgumentException>(() =>
            RegisterUser.Execute(
                "Tony",
                "Password123",
                30,
                "tonyexample.com"));
    }
}