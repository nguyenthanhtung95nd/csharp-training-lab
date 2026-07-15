using Xunit;

public class ParticipantValidatorTests
{
    [Fact]
    public void ValidateParticipants_ShouldReturnTrue_WhenAllParticipantsAreValid()
    {
        var participants = new List<Participant>
        {
            new("Alice", 25, "alice@test.com"),
            new("Bob", 30, "bob@test.com")
        };

        Assert.True(
            ParticipantValidator.ValidateParticipants(participants));
    }

    [Fact]
    public void ValidateParticipants_ShouldReturnFalse_WhenParticipantIsUnder18()
    {
        var participants = new List<Participant>
        {
            new("Alice", 17, "alice@test.com")
        };

        Assert.False(
            ParticipantValidator.ValidateParticipants(participants));
    }

    [Fact]
    public void ValidateParticipants_ShouldReturnFalse_WhenNameIsWhitespace()
    {
        var participants = new List<Participant>
        {
            new("   ", 25, "alice@test.com")
        };

        Assert.False(
            ParticipantValidator.ValidateParticipants(participants));
    }

    [Fact]
    public void ValidateParticipants_ShouldReturnFalse_WhenEmailIsDuplicated()
    {
        var participants = new List<Participant>
        {
            new("Alice", 25, "test@test.com"),
            new("Bob", 28, "test@test.com")
        };

        Assert.False(
            ParticipantValidator.ValidateParticipants(participants));
    }

    [Fact]
    public void ValidateParticipants_ShouldReturnFalse_WhenEmailIsWhitespace()
    {
        var participants = new List<Participant>
        {
            new("Alice", 25, " ")
        };

        Assert.False(
            ParticipantValidator.ValidateParticipants(participants));
    }

    [Fact]
    public void ValidateParticipants_ShouldReturnFalse_WhenListIsEmpty()
    {
        Assert.False(
            ParticipantValidator.ValidateParticipants(
                new List<Participant>()));
    }

    [Fact]
    public void ValidateParticipants_ShouldThrow_WhenParticipantsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ParticipantValidator.ValidateParticipants(null!));
    }
}