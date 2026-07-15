/*
 * ============================================================================
 * Exercise 045 - Abstract Shapes
 *
 * Description
 * ----------------------------------------------------------------------------
 * Practice inheritance and abstract classes by implementing geometric shapes.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * Complete the Circle and Rectangle classes.
 *
 * Shape
 * - Abstract class
 * - CalculateArea()
 * - CalculatePerimeter()
 *
 * Circle
 * - Radius must be greater than zero.
 * - Area = PI × r²
 * - Perimeter = 2 × PI × r
 *
 * Rectangle
 * - Width and Height must be greater than zero.
 * - Area = width × height
 * - Perimeter = 2 × (width + height)
 *
 * Throw ArgumentOutOfRangeException for invalid dimensions.
 * ============================================================================
 */

public abstract class Shape
{
    public abstract double CalculateArea();

    public abstract double CalculatePerimeter();
}

public class Circle : Shape
{
    private readonly double _radius;

    public Circle(double radius)
    {
        if (radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius));
        }

        _radius = radius;
    }

    // TODO
}

public class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        _width = width;
        _height = height;
    }

    // TODO
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 045");
    }
}