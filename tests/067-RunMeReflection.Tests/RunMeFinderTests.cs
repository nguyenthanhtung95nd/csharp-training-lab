using Xunit;

namespace RunMeReflection.Tests;

public class RunMeFinderTests
{
    private class Sample
    {
        [RunMe]
        public void Start() { }

        public void Stop() { }

        [RunMe]
        public void Execute() { }

        private void Hidden() { }
    }

    [Fact]
    public void Should_Throw_When_Type_Is_Null()
    {
        Assert.Throws<ArgumentNullException>(
            () => RunMeFinder.GetMarkedMethodNames(null!));
    }

    [Fact]
    public void Should_Return_All_Marked_Methods()
    {
        var result = RunMeFinder.GetMarkedMethodNames(typeof(Sample));

        Assert.Equal(2, result.Count);
        Assert.Contains("Start", result);
        Assert.Contains("Execute", result);
    }

    [Fact]
    public void Should_Not_Return_Unmarked_Methods()
    {
        var result = RunMeFinder.GetMarkedMethodNames(typeof(Sample));

        Assert.DoesNotContain("Stop", result);
        Assert.DoesNotContain("Hidden", result);
    }

    [Fact]
    public void Should_Return_Empty_List_When_No_Methods_Are_Marked()
    {
        var result = RunMeFinder.GetMarkedMethodNames(typeof(string));

        Assert.Empty(result);
    }
}