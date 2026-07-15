/*
 * ============================================================================
 * Exercise 074 - Aggregate Sales Data by Category
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement GetCategoryStatistics() that groups sales by category and returns
 * statistics for each category.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      IEnumerable<Sale> sales
 *
 * Return:
 *      List<CategoryStatistics>
 *
 * Each CategoryStatistics contains:
 *      Category
 *      TotalSales
 *      SaleCount
 *      AverageSale
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Group by Category.
 * - TotalSales = Sum of Amount.
 * - SaleCount = Number of sales.
 * - AverageSale = Average Amount.
 * - Order the result alphabetically by Category.
 * - Categories with no sales should not appear.
 * - Throw ArgumentNullException if sales is null.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * Electronics:
 *      100
 *      200
 *
 * =>
 * Category = "Electronics"
 * TotalSales = 300
 * SaleCount = 2
 * AverageSale = 150
 * ============================================================================
 */

using System;
using System.Collections.Generic;

public static class SalesAnalyzer
{
    public static List<CategoryStatistics> GetCategoryStatistics(
        IEnumerable<Sale> sales)
    {
        if (sales is null)
        {
            throw new ArgumentNullException(nameof(sales));
        }

        throw new NotImplementedException();
    }
}

public record Sale(string Category, decimal Amount);

public record CategoryStatistics(
    string Category,
    decimal TotalSales,
    int SaleCount,
    decimal AverageSale);

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 074");
    }
}