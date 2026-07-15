using Xunit;

public class ConstructorChainingInheritanceTests
{
    [Fact]
    public void Employee_Name_Only_Sets_Id_To_Zero()
    {
        var employee = new Employee("John");

        Assert.Equal("John", employee.Name);
        Assert.Equal(0, employee.Id);
    }

    [Fact]
    public void Employee_Full_Constructor_Works()
    {
        var employee = new Employee("John", 5);

        Assert.Equal("John", employee.Name);
        Assert.Equal(5, employee.Id);
    }

    [Fact]
    public void Manager_Name_And_Department_Sets_Id_To_Zero()
    {
        var manager = new Manager("Alice", "IT");

        Assert.Equal("Alice", manager.Name);
        Assert.Equal(0, manager.Id);
        Assert.Equal("IT", manager.Department);
    }

    [Fact]
    public void Manager_Full_Constructor_Works()
    {
        var manager = new Manager("Bob", 10, "HR");

        Assert.Equal("Bob", manager.Name);
        Assert.Equal(10, manager.Id);
        Assert.Equal("HR", manager.Department);
    }

    [Fact]
    public void Different_Managers_Have_Independent_Data()
    {
        var manager1 = new Manager("Alice", "IT");
        var manager2 = new Manager("Bob", 20, "Finance");

        Assert.NotEqual(manager1.Name, manager2.Name);
        Assert.NotEqual(manager1.Department, manager2.Department);
    }
}