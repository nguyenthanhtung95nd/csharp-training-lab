using System;
using Xunit;

public class SystemInspectorTests
{
    [Fact]
    public void ProcessorCount_ShouldBeGreaterThanZero()
    {
        var info = SystemInspector.GetSystemInfo();

        Assert.True(info.ProcessorCount > 0);
    }

    [Fact]
    public void Is64BitProcess_ShouldMatchEnvironment()
    {
        var info = SystemInspector.GetSystemInfo();

        Assert.Equal(
            Environment.Is64BitProcess,
            info.Is64BitProcess);
    }

    [Fact]
    public void ProcessorCount_ShouldMatchEnvironment()
    {
        var info = SystemInspector.GetSystemInfo();

        Assert.Equal(
            Environment.ProcessorCount,
            info.ProcessorCount);
    }

    [Fact]
    public void OperatingSystem_ShouldBeValid()
    {
        var info = SystemInspector.GetSystemInfo();

        Assert.Contains(
            info.OperatingSystem,
            new[]
            {
                "Windows",
                "Linux",
                "macOS",
                "Unknown"
            });
    }

    [Fact]
    public void Record_ShouldNotBeNull()
    {
        var info = SystemInspector.GetSystemInfo();

        Assert.NotNull(info);
    }
}