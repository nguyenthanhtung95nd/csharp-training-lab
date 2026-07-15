using FluentAssertions;

namespace CheckInterfaceImplementation.Tests;

public class TypeInspectorTests
{
    [Fact]
    public void ImplementsInterface_ShouldReturnTrue_WhenInterfaceIsImplemented()
    {
        var result = TypeInspector.ImplementsInterface(
            typeof(List<int>),
            typeof(IEnumerable));

        result.Should().BeTrue();
    }

    [Fact]
    public void ImplementsInterface_ShouldReturnFalse_WhenInterfaceIsNotImplemented()
    {
        var result = TypeInspector.ImplementsInterface(
            typeof(string),
            typeof(IDisposable));

        result.Should().BeFalse();
    }

    [Fact]
    public void ImplementsInterface_ShouldReturnFalse_WhenSecondTypeIsNotAnInterface()
    {
        var result = TypeInspector.ImplementsInterface(
            typeof(string),
            typeof(string));

        result.Should().BeFalse();
    }

    [Fact]
    public void ImplementsInterface_ShouldThrow_WhenTypeIsNull()
    {
        var action = () => TypeInspector.ImplementsInterface(
            null!,
            typeof(IEnumerable));

        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ImplementsInterface_ShouldThrow_WhenInterfaceTypeIsNull()
    {
        var action = () => TypeInspector.ImplementsInterface(
            typeof(string),
            null!);

        action.Should().Throw<ArgumentNullException>();
    }
}