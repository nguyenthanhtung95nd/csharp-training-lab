using System;
using System.Collections.Generic;
using Xunit;

public class WizardNameGeneratorTests
{
    [Fact]
    public void ShouldThrow_WhenNamesIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            WizardNameGenerator.GenerateWizardName(
                null!,
                new List<string> { "Wise" },
                new Random()));
    }

    [Fact]
    public void ShouldThrow_WhenTitlesIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            WizardNameGenerator.GenerateWizardName(
                new List<string> { "Magnus" },
                null!,
                new Random()));
    }

    [Fact]
    public void ShouldThrow_WhenRandomIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            WizardNameGenerator.GenerateWizardName(
                new List<string> { "Magnus" },
                new List<string> { "Wise" },
                null!));
    }

    [Fact]
    public void ShouldThrow_WhenNamesIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            WizardNameGenerator.GenerateWizardName(
                new List<string>(),
                new List<string> { "Wise" },
                new Random()));
    }

    [Fact]
    public void ShouldThrow_WhenTitlesIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            WizardNameGenerator.GenerateWizardName(
                new List<string> { "Magnus" },
                new List<string>(),
                new Random()));
    }

    [Fact]
    public void ShouldReturnExpectedFormat()
    {
        var names = new List<string> { "Magnus" };
        var titles = new List<string> { "Wise" };

        var result = WizardNameGenerator.GenerateWizardName(
            names,
            titles,
            new Random(1));

        Assert.Equal("Magnus the Wise", result);
    }

    [Fact]
    public void ShouldReturnValueFromProvidedLists()
    {
        var names = new List<string>
        {
            "Magnus",
            "Seraphina",
            "Aldous"
        };

        var titles = new List<string>
        {
            "Wise",
            "Shadow",
            "Arcane"
        };

        var result = WizardNameGenerator.GenerateWizardName(
            names,
            titles,
            new Random(123));

        Assert.Contains(
            result.Split(" the ")[0],
            names);

        Assert.Contains(
            result.Split(" the ")[1],
            titles);
    }

    [Fact]
    public void SameSeed_ShouldProduceSameResult()
    {
        var names = new List<string>
        {
            "Magnus",
            "Seraphina",
            "Aldous"
        };

        var titles = new List<string>
        {
            "Wise",
            "Shadow",
            "Arcane"
        };

        var random1 = new Random(42);
        var random2 = new Random(42);

        var result1 = WizardNameGenerator.GenerateWizardName(
            names,
            titles,
            random1);

        var result2 = WizardNameGenerator.GenerateWizardName(
            names,
            titles,
            random2);

        Assert.Equal(result1, result2);
    }
}