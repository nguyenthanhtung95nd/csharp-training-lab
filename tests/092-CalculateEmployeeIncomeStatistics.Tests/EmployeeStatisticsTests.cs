using Xunit;

public class EmployeeStatisticsTests
{
    [Fact]
    public void CalculateIncomeStatistics_ShouldCalculateStatistics_ForEvenCount()
    {
        var incomes = new List<decimal>
        {
            3000, 5000, 3000, 4000
        };

        var result = EmployeeStatistics.CalculateIncomeStatistics(incomes);

        Assert.Equal(3750m, result.Average);
        Assert.Equal(3500m, result.Median);
        Assert.Equal(3000m, result.Mode);
        Assert.Equal(3000m, result.Minimum);
        Assert.Equal(5000m, result.Maximum);
    }

    [Fact]
    public void CalculateIncomeStatistics_ShouldCalculateMedian_ForOddCount()
    {
        var incomes = new List<decimal>
        {
            1000, 2000, 3000
        };

        var result = EmployeeStatistics.CalculateIncomeStatistics(incomes);

        Assert.Equal(2000m, result.Median);
    }

    [Fact]
    public void CalculateIncomeStatistics_ShouldReturnSmallestMode_WhenTie()
    {
        var incomes = new List<decimal>
        {
            1000, 1000, 2000, 2000
        };

        var result = EmployeeStatistics.CalculateIncomeStatistics(incomes);

        Assert.Equal(1000m, result.Mode);
    }

    [Fact]
    public void CalculateIncomeStatistics_ShouldThrow_WhenListIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            EmployeeStatistics.CalculateIncomeStatistics(null!));
    }

    [Fact]
    public void CalculateIncomeStatistics_ShouldThrow_WhenListIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            EmployeeStatistics.CalculateIncomeStatistics(
                new List<decimal>()));
    }
}