/*
 * ============================================================================
 * Exercise 038 - House Record
 *
 * Description
 * ----------------------------------------------------------------------------
 * Create an immutable House type using a record.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Use a public record named House.
 * - Include the following properties:
 *      Address      (string)
 *      FloorArea    (decimal)
 *      BedroomCount (int)
 *      HasGarage    (bool)
 * - The record should provide:
 *      • Value-based equality
 *      • Generated GetHashCode()
 *      • Generated ToString()
 *      • Immutability
 *      • Deconstruction
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * var house =
 *     new House(
 *         "123 Main St",
 *         120.5m,
 *         3,
 *         true);
 *
 * var (address, area, bedrooms, garage) = house;
 *
 * address  => "123 Main St"
 * area     => 120.5m
 * bedrooms => 3
 * garage   => true
 * ============================================================================
 */

using System;

// TODO:
// Create the House record here.

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 038");
    }
}