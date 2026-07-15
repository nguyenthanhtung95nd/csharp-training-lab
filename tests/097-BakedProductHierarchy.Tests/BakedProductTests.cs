using Xunit;

public class BakedProductTests
{
    [Fact]
    public void Bread_ShouldUseDefaultDescription()
    {
        BakedProduct bread = new Bread();

        Assert.Equal(
            "A generic baked product",
            bread.Description);
    }

    [Fact]
    public void Bread_ShouldReturnCorrectInstruction()
    {
        BakedProduct bread = new Bread();

        Assert.Equal(
            "Bake at 220°C for 30 minutes",
            bread.GetBakingInstruction());
    }

    [Fact]
    public void Cake_ShouldOverrideDescription()
    {
        BakedProduct cake = new Cake();

        Assert.Equal(
            "A sweet and festive cake",
            cake.Description);
    }

    [Fact]
    public void Cake_ShouldReturnCorrectInstruction()
    {
        BakedProduct cake = new Cake();

        Assert.Equal(
            "Bake at 180°C for 45 minutes",
            cake.GetBakingInstruction());
    }

    [Fact]
    public void Bread_And_Cake_ShouldBeAssignableToBaseType()
    {
        BakedProduct bread = new Bread();
        BakedProduct cake = new Cake();

        Assert.IsAssignableFrom<BakedProduct>(bread);
        Assert.IsAssignableFrom<BakedProduct>(cake);
    }

    [Fact]
    public void Polymorphism_ShouldCallCorrectImplementation()
    {
        BakedProduct[] products =
        {
            new Bread(),
            new Cake()
        };

        Assert.Equal(
            "Bake at 220°C for 30 minutes",
            products[0].GetBakingInstruction());

        Assert.Equal(
            "Bake at 180°C for 45 minutes",
            products[1].GetBakingInstruction());
    }
}