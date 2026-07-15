using System.Collections.Generic;
using Xunit;

public class WordDictionaryTests
{
    [Fact]
    public void AddWord_ShouldIncreaseCount()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("cat", "Animal");

        Assert.Equal(1, dictionary.Count);
    }

    [Fact]
    public void GetDefinition_ShouldReturnDefinition()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("apple", "Fruit");

        Assert.Equal("Fruit", dictionary.GetDefinition("apple"));
    }

    [Fact]
    public void AddWord_Duplicate_ShouldThrow()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("cat", "Animal");

        Assert.Throws<ArgumentException>(() =>
            dictionary.AddWord("cat", "Pet"));
    }

    [Fact]
    public void GetDefinition_NotFound_ShouldThrow()
    {
        var dictionary = new WordDictionary();

        Assert.Throws<KeyNotFoundException>(() =>
            dictionary.GetDefinition("dog"));
    }

    [Fact]
    public void Count_ShouldReflectNumberOfWords()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("banana", "Yellow");
        dictionary.AddWord("apple", "Fruit");
        dictionary.AddWord("cat", "Animal");

        Assert.Equal(3, dictionary.Count);
    }

    [Fact]
    public void SortedList_ShouldStoreAllWords()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("zebra", "Animal");
        dictionary.AddWord("apple", "Fruit");
        dictionary.AddWord("mouse", "Animal");

        Assert.Equal("Fruit", dictionary.GetDefinition("apple"));
        Assert.Equal("Animal", dictionary.GetDefinition("mouse"));
        Assert.Equal("Animal", dictionary.GetDefinition("zebra"));
    }

    [Fact]
    public void Words_AreCaseSensitive()
    {
        var dictionary = new WordDictionary();

        dictionary.AddWord("Cat", "Upper");
        dictionary.AddWord("cat", "Lower");

        Assert.Equal(2, dictionary.Count);
        Assert.Equal("Upper", dictionary.GetDefinition("Cat"));
        Assert.Equal("Lower", dictionary.GetDefinition("cat"));
    }
}