using FluentAssertions;

namespace SystemTextJsonSerialization.Tests;

public class JsonConverterHelperTests
{
    [Fact]
    public void ToJson_ShouldSerializePerson()
    {
        var person = new Person("John", 30);

        var json = JsonConverterHelper.ToJson(person);

        json.Should().Contain("\"Name\":\"John\"");
        json.Should().Contain("\"Age\":30");
    }

    [Fact]
    public void FromJson_ShouldDeserializePerson()
    {
        var json = "{\"Name\":\"Alice\",\"Age\":25}";

        var person = JsonConverterHelper.FromJson(json);

        person.Name.Should().Be("Alice");
        person.Age.Should().Be(25);
    }

    [Fact]
    public void SerializeThenDeserialize_ShouldPreserveValues()
    {
        var original = new Person("Bob", 40);

        var json = JsonConverterHelper.ToJson(original);
        var restored = JsonConverterHelper.FromJson(json);

        restored.Name.Should().Be(original.Name);
        restored.Age.Should().Be(original.Age);
    }

    [Fact]
    public void ToJson_ShouldReturnValidJson()
    {
        var person = new Person("David", 18);

        var json = JsonConverterHelper.ToJson(person);

        json.Should().StartWith("{");
        json.Should().EndWith("}");
    }
}