using Xunit;

public class WeekScheduleTests
{
    [Fact]
    public void Can_Store_And_Retrieve_By_DayOfWeek()
    {
        var schedule = new WeekSchedule();

        schedule[DayOfWeek.Monday] = "Team Meeting";

        Assert.Equal("Team Meeting", schedule[DayOfWeek.Monday]);
    }

    [Fact]
    public void Can_Store_And_Retrieve_By_String()
    {
        var schedule = new WeekSchedule();

        schedule["Tuesday"] = "Code Review";

        Assert.Equal("Code Review", schedule["Tuesday"]);
    }

    [Fact]
    public void String_Indexer_Is_Case_Insensitive()
    {
        var schedule = new WeekSchedule();

        schedule["MONDAY"] = "Planning";

        Assert.Equal("Planning", schedule["monday"]);
    }

    [Fact]
    public void Returns_Null_When_No_Note_Exists()
    {
        var schedule = new WeekSchedule();

        Assert.Null(schedule[DayOfWeek.Friday]);
    }

    [Fact]
    public void Throws_For_Invalid_Day_Name()
    {
        var schedule = new WeekSchedule();

        Assert.Throws<ArgumentException>(
            () => schedule["Holiday"]);
    }
}