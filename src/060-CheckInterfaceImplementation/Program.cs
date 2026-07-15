/*
 * ============================================================================
 * Exercise 060 - Check Interface Implementation
 *
 * Description
 * ----------------------------------------------------------------------------
 * Implement a reflection-based method that determines whether a class
 * implements a specified interface.
 *
 * Requirements
 * ----------------------------------------------------------------------------
 * Implement:
 *
 *      bool ImplementsInterface(Type type, Type interfaceType)
 *
 * - Return true if 'type' implements 'interfaceType'.
 * - Return false if 'interfaceType' is not actually an interface.
 * - Use reflection to perform the check.
 * - ArgumentNullException for null arguments is already implemented.
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * ImplementsInterface(typeof(List<int>), typeof(IEnumerable))
 * => true
 *
 * ImplementsInterface(typeof(string), typeof(IDisposable))
 * => false
 *
 * ImplementsInterface(typeof(string), typeof(string))
 * => false
 * ============================================================================
 */

public static class TypeInspector
{
    public static bool ImplementsInterface(
        Type type,
        Type interfaceType)
    {
        if (type is null)
            throw new ArgumentNullException(nameof(type));

        if (interfaceType is null)
            throw new ArgumentNullException(nameof(interfaceType));

        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 060");
    }
}