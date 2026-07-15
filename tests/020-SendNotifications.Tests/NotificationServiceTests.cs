using Xunit;

public class NotificationServiceTests
{
    [Fact]
    public void Sends_Message_To_All_Channels()
    {
        var notifications = new INotification[]
        {
            new EmailNotification(),
            new SmsNotification()
        };

        var result = NotificationService.SendToAll(
            notifications,
            "Tony",
            "Hello");

        Assert.Equal(2, result.Count);

        Assert.Equal(
            "Email sent to Tony: Hello",
            result[0]);

        Assert.Equal(
            "SMS sent to Tony: Hello",
            result[1]);
    }

    [Fact]
    public void Returns_Empty_List_When_No_Notifications()
    {
        var result = NotificationService.SendToAll(
            Array.Empty<INotification>(),
            "Tony",
            "Hello");

        Assert.Empty(result);
    }

    [Fact]
    public void Works_With_Single_Channel()
    {
        var notifications = new INotification[]
        {
            new EmailNotification()
        };

        var result = NotificationService.SendToAll(
            notifications,
            "Alice",
            "Welcome");

        Assert.Single(result);

        Assert.Equal(
            "Email sent to Alice: Welcome",
            result[0]);
    }
}