/*
 * ============================================================================
 * Exercise 024 - Matrix Addition
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a Matrix class.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * - Store values in a 2D array.
 * - Provide an indexer: matrix[row, column]
 * - Overload the + operator.
 * - Matrix dimensions must match.
 *
 * Throw ArgumentException when dimensions differ.
 * ============================================================================
 */

public class Matrix
{
    private readonly int[,] _data;
    private readonly int _rows;
    private readonly int _columns;

    public Matrix(int rows, int columns)
    {
        _rows = rows;
        _columns = columns;
        _data = new int[rows, columns];
    }

    public int this[int row, int column]
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    public static Matrix operator +(Matrix left, Matrix right)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 024");
    }
}