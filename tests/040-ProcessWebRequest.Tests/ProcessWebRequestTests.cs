using System;
using Xunit;

public class ProcessWebRequestTests
{
    [Fact]
    public void Throws_When_Url_Is_Null()
    {
        Assert.Throws<ArgumentException>(() =>
            ProcessWebRequest.Process(null!));
    }

    [Fact]
    public void Throws_When_Url_Is_Empty()
    {
        Assert.Throws<ArgumentException>(() =>
            ProcessWebRequest.Process(string.Empty));
    }

    [Fact]
    public void Returns_Success_When_Request_Succeeds()
    {
        var result =
            ProcessWebRequest.Process("https://example.com");

        Assert.Equal("Success", result);
    }

    [Fact]
    public void Returns_NotFound_Message()
    {
        var result =
            ProcessWebRequest.Process("notfound");

        Assert.Equal(
            "404: The requested resource was not found.",
            result);
    }

    [Fact]
    public void Returns_InternalServerError_Message()
    {
        var result =
            ProcessWebRequest.Process("servererror");

        Assert.Equal(
            "500: An internal server error occurred.",
            result);
    }

    [Fact]
    public void Returns_Generic_Message_For_Other_Status_Codes()
    {
        var result =
            ProcessWebRequest.Process("forbidden");

        Assert.Equal(
            "An unexpected HTTP error occurred.",
            result);
    }
}