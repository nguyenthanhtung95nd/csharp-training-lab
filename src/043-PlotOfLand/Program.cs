/*
 * ============================================================================
 * Exercise 043 - Plot Of Land
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a PlotOfLand class that demonstrates the differences between
 * double and decimal.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - AreaInAcres is stored as double.
 * - PricePerAcre is stored as decimal.
 * - Throw ArgumentOutOfRangeException if either value is negative.
 * - TotalPrice is:
 *
 *      AreaInAcres × PricePerAcre
 *
 *   and returned as decimal.
 *
 * - IsAreaEqualTo(other)
 *      Returns true when the difference between AreaInAcres values is
 *      less than or equal to 0.0001.
 *      Returns false when other is null.
 *
 * - IsPriceEqualTo(other)
 *      Returns true when PricePerAcre values are exactly equal.
 *      Returns false when other is null.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * Plot A
 * Area = 10.0
 * Price = 1000
 *
 * TotalPrice
 * => 10000
 *
 * Area comparison
 * 10.00000 vs 10.00005
 * => true
 *
 * Price comparison
 * 1000 vs 1000
 * => true
 * ============================================================================
 */

using System;

public class PlotOfLand
{
    private const double Margin = 0.0001;

    public double AreaInAcres { get; }

    public decimal PricePerAcre { get; }

    public PlotOfLand(
        double areaInAcres,
        decimal pricePerAcre)
    {
        throw new NotImplementedException();
    }

    public decimal TotalPrice
        => throw new NotImplementedException();

    public bool IsAreaEqualTo(
        PlotOfLand? other)
    {
        throw new NotImplementedException();
    }

    public bool IsPriceEqualTo(
        PlotOfLand? other)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 043");
    }
}