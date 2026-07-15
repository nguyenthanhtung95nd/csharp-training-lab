using Xunit;

public class ProductNameBrandComparerTests
{
    private readonly ProductNameBrandComparer _comparer = new();

    [Fact]
    public void Equals_BothNull_ReturnsTrue()
    {
    }

    [Fact]
    public void Equals_OneNull_ReturnsFalse()
    {
    }

    [Fact]
    public void Equals_SameNameAndBrandDifferentPrice_ReturnsTrue()
    {
    }

    [Fact]
    public void Equals_DifferentBrand_ReturnsFalse()
    {
    }

    [Fact]
    public void Equals_DifferentName_ReturnsFalse()
    {
    }

    [Fact]
    public void GetHashCode_SameNameAndBrand_ReturnsSameHash()
    {
    }

    [Fact]
    public void GetHashCode_Null_ThrowsArgumentNullException()
    {
    }
}