using Xunit;

public class ReportManagerTests
{
    [Fact]
    public void Report_ShouldNotBeCreated_BeforeAccess()
    {
        Report.Reset();

        var manager = new ReportManager("Annual");

        Assert.False(Report.Created);
    }

    [Fact]
    public void Report_ShouldBeCreated_OnFirstAccess()
    {
        Report.Reset();

        var manager = new ReportManager("Annual");

        var report = manager.Report;

        Assert.True(Report.Created);
        Assert.Equal("Annual", report.Name);
    }

    [Fact]
    public void Report_ShouldReturnSameInstance()
    {
        Report.Reset();

        var manager = new ReportManager("Sales");

        var first = manager.Report;
        var second = manager.Report;

        Assert.Same(first, second);
    }

    [Fact]
    public void Report_ShouldPreserveName()
    {
        Report.Reset();

        var manager = new ReportManager("Monthly Report");

        Assert.Equal("Monthly Report", manager.Report.Name);
    }

    [Fact]
    public void MultipleManagers_ShouldCreateIndependentReports()
    {
        Report.Reset();

        var manager1 = new ReportManager("A");
        var manager2 = new ReportManager("B");

        var report1 = manager1.Report;
        var report2 = manager2.Report;

        Assert.NotSame(report1, report2);
        Assert.Equal("A", report1.Name);
        Assert.Equal("B", report2.Name);
    }
}