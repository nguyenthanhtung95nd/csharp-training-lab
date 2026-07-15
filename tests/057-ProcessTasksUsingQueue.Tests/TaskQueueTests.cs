using Xunit;

public class TaskQueueTests
{
    [Fact]
    public void QueueTask_Should_Add_Task()
    {
        var queue = new TaskQueue();

        queue.QueueTask("Build");

        var output = CaptureConsole(() => queue.RunTask());

        Assert.Contains("Processing: Build", output);
        Assert.Contains("All tasks completed.", output);
    }

    [Fact]
    public void RunTask_Should_Process_In_FIFO_Order()
    {
        var queue = new TaskQueue();

        queue.QueueTask("Build");
        queue.QueueTask("Test");

        var output1 = CaptureConsole(() => queue.RunTask());
        var output2 = CaptureConsole(() => queue.RunTask());

        Assert.Contains("Processing: Build", output1);
        Assert.Contains("Processing: Test", output2);
        Assert.Contains("All tasks completed.", output2);
    }

    [Fact]
    public void RunTask_Should_Print_Message_When_Queue_Is_Empty()
    {
        var queue = new TaskQueue();

        var output = CaptureConsole(() => queue.RunTask());

        Assert.Equal("No tasks to run." + Environment.NewLine, output);
    }

    private static string CaptureConsole(Action action)
    {
        var writer = new StringWriter();
        var original = Console.Out;

        Console.SetOut(writer);

        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return writer.ToString();
    }
}