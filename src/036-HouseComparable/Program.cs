/*
 * ============================================================================
 * Exercise 036 - House Comparable
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement IComparable<House> so houses can be sorted by FloorArea.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Implement IComparable<House>.
 * - Compare houses by FloorArea in ascending order.
 * - Return:
 *      < 0 if this house is smaller.
 *      = 0 if both houses have the same FloorArea.
 *      > 0 if this house is larger.
 * - If other is null, the current instance is considered greater.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * 80m² vs 120m²
 * => negative value
 *
 * 120m² vs 120m²
 * => 0
 *
 * 180m² vs 100m²
 * => positive value
 *
 * house.CompareTo(null)
 * => positive value
 * ============================================================================
 */

using System;

public class House : IComparable<House>
{
    public string Address { get; }

    public decimal FloorArea { get; }

    public House(string address, decimal floorArea)
    {
        Address = address;
        FloorArea = floorArea;
    }

    // TODO:
    // Implement IComparable<House>.
    public int CompareTo(House? other)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 036");
    }
}