using Xunit;

public class TaskItemTests
{
    [Fact]
    public void Create_Assigns_Description()
    {
        var task = TaskItem.Create("Write unit tests");

        Assert.Equal("Write unit tests", task.Description);
    }

    [Fact]
    public void Create_Generates_Non_Empty_Guid()
    {
        var task = TaskItem.Create("Deploy");

        Assert.NotEqual(Guid.Empty, task.Id);
    }

    [Fact]
    public void Create_Generates_Different_Guids()
    {
        var first = TaskItem.Create("Task A");
        var second = TaskItem.Create("Task B");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void ToString_Returns_Formatted_Text()
    {
        var task = TaskItem.Create("Fix API");

        var text = task.ToString();

        Assert.StartsWith("Task [", text);
        Assert.Contains("Fix API", text);
    }

    [Fact]
    public void ToString_Contains_Guid_Prefix()
    {
        var task = TaskItem.Create("Sample");

        var prefix = task.Id.ToString()[..8];

        Assert.Contains(prefix, task.ToString());
    }
}