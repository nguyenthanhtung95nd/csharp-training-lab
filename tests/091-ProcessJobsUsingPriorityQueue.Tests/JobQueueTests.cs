using Xunit;

public class JobQueueTests
{
    [Fact]
    public void ProcessJobs_ShouldReturnJobsInPriorityOrder()
    {
        var jobs = new List<Job>
        {
            new("Deploy", 3),
            new("Backup", 1),
            new("Test", 2)
        };

        var result = JobQueue.ProcessJobs(jobs);

        Assert.Equal(
            new[] { "Backup", "Test", "Deploy" },
            result);
    }

    [Fact]
    public void ProcessJobs_ShouldReturnEmpty_WhenNoJobs()
    {
        var result = JobQueue.ProcessJobs(new List<Job>());

        Assert.Empty(result);
    }

    [Fact]
    public void ProcessJobs_ShouldHandleSingleJob()
    {
        var result = JobQueue.ProcessJobs(
            new List<Job>
            {
                new("Build", 5)
            });

        Assert.Single(result);
        Assert.Equal("Build", result[0]);
    }

    [Fact]
    public void ProcessJobs_ShouldContainAllJobs_WhenPrioritiesAreEqual()
    {
        var jobs = new List<Job>
        {
            new("A", 1),
            new("B", 1),
            new("C", 1)
        };

        var result = JobQueue.ProcessJobs(jobs);

        Assert.Equal(3, result.Count);
        Assert.Contains("A", result);
        Assert.Contains("B", result);
        Assert.Contains("C", result);
    }

    [Fact]
    public void ProcessJobs_ShouldThrow_WhenJobsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            JobQueue.ProcessJobs(null!));
    }
}