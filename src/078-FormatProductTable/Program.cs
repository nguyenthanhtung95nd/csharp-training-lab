/*
 * ============================================================================
 * Exercise 078 - Format a Product Table
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement FormatProductTable() that formats a list of products into a
 * fixed-width text table.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Input:
 *      List<Product> products
 *
 * Product
 * ----------------------------------------------------------------------------
 * Name      : string
 * Quantity  : int
 * Price     : decimal
 *
 * Output
 * ----------------------------------------------------------------------------
 * Return a string where each product occupies one line.
 *
 * Columns:
 *
 * - Name
 *      Left aligned
 *      Width = 15
 *
 * - Quantity
 *      Right aligned
 *      Width = 8
 *
 * - Price
 *      Right aligned
 *      Width = 10
 *      Prefixed with '$'
 *      (Example: $2.49)
 *
 * Columns are separated by '|'.
 *
 * There is NO table header.
 *
 * Assume:
 * ----------------------------------------------------------------------------
 * - Product names never exceed 15 characters.
 * - Quantity always fits in 8 characters.
 * - Price (including '$') always fits in 10 characters.
 *
 * Example
 * ----------------------------------------------------------------------------
 *
 * Apple               |      12|     $2.50
 * Banana              |       5|     $1.20
 * Orange              |      30|     $0.99
 *
 * Throw ArgumentNullException if products is null.
 * ============================================================================
 */

using System;
using System.Collections.Generic;
using System.Globalization;

public record Product(
    string Name,
    int Quantity,
    decimal Price);

public static class TableFormatter
{
    public static string FormatProductTable(List<Product> products)
    {
        if (products is null)
        {
            throw new ArgumentNullException(nameof(products));
        }

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 078");
    }
}