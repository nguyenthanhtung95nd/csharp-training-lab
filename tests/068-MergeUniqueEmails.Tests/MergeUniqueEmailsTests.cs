using FluentAssertions;

namespace _068_MergeUniqueEmails.Tests;

public class MergeUniqueEmailsTests
{
    [Fact]
    public void Should_Merge_All_When_No_Duplicates()
    {
        var users1 = new[]
        {
            new User(1, "john@test.com")
        };

        var users2 = new[]
        {
            new User(2, "alice@test.com")
        };

        var result = UserUtils.MergeUniqueEmails(users1, users2);

        result.Should().HaveCount(2);
        result[0].Email.Should().Be("john@test.com");
        result[1].Email.Should().Be("alice@test.com");
    }

    [Fact]
    public void Should_Prefer_User_From_First_Collection()
    {
        var users1 = new[]
        {
            new User(1, "john@test.com")
        };

        var users2 = new[]
        {
            new User(99, "john@test.com")
        };

        var result = UserUtils.MergeUniqueEmails(users1, users2);

        result.Should().HaveCount(1);
        result[0].Id.Should().Be(1);
    }

    [Fact]
    public void Should_Preserve_Order_Of_First_Appearance()
    {
        var users1 = new[]
        {
            new User(1, "john@test.com"),
            new User(2, "alice@test.com")
        };

        var users2 = new[]
        {
            new User(3, "bob@test.com"),
            new User(4, "charlie@test.com")
        };

        var result = UserUtils.MergeUniqueEmails(users1, users2);

        result.Select(x => x.Email)
            .Should()
            .ContainInOrder(
                "john@test.com",
                "alice@test.com",
                "bob@test.com",
                "charlie@test.com");
    }

    [Fact]
    public void Should_Remove_Duplicates_From_Second_Collection()
    {
        var users1 = new[]
        {
            new User(1, "john@test.com")
        };

        var users2 = new[]
        {
            new User(2, "john@test.com"),
            new User(3, "alice@test.com")
        };

        var result = UserUtils.MergeUniqueEmails(users1, users2);

        result.Should().HaveCount(2);

        result.Select(x => x.Email)
            .Should()
            .ContainInOrder(
                "john@test.com",
                "alice@test.com");
    }

    [Fact]
    public void Should_Return_Empty_When_Both_Collections_Are_Empty()
    {
        var result = UserUtils.MergeUniqueEmails(
            Enumerable.Empty<User>(),
            Enumerable.Empty<User>());

        result.Should().BeEmpty();
    }
}