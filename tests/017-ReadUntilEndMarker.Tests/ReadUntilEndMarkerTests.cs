using Xunit;

public class ReadUntilEndMarkerTests
{
    [Fact]
    public void Returns_Text_Before_End_Marker()
    {
        var result = ReadUntilEndMarker.Execute(
            "Hello there_END_my friend");

        Assert.Equal("Hello there", result);
    }

    [Fact]
    public void Returns_Original_String_When_Marker_Not_Found()
    {
        var result = ReadUntilEndMarker.Execute(
            "No marker here");

        Assert.Equal("No marker here", result);
    }

    [Fact]
    public void Returns_Empty_String_When_Marker_Is_At_Start()
    {
        var result = ReadUntilEndMarker.Execute(
            "_END_Hello");

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void Returns_Entire_String_When_Input_Is_Empty()
    {
        var result = ReadUntilEndMarker.Execute(string.Empty);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void Stops_At_First_End_Marker()
    {
        var result = ReadUntilEndMarker.Execute(
            "ABC_END_DEF_END_XYZ");

        Assert.Equal("ABC", result);
    }
}