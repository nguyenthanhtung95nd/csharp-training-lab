/*
 * ============================================================================
 * Exercise 020 - Send Notifications
 *
 * Description
 * ----------------------------------------------------------------------------
 * Create an INotification interface.
 *
 * EmailNotification and SmsNotification must implement it.
 *
 * NotificationService.SendToAll() should send a message
 * through every notification channel.
 *
 * For testing purposes each notification should return
 * a string describing what was sent.
 * ============================================================================
 */

public interface INotification
{
    string Send(string recipient, string message);
}

public class EmailNotification : INotification
{
    public string Send(string recipient, string message)
    {
        throw new NotImplementedException();
    }
}

public class SmsNotification : INotification
{
    public string Send(string recipient, string message)
    {
        throw new NotImplementedException();
    }
}

public static class NotificationService
{
    public static List<string> SendToAll(
        IEnumerable<INotification> notifications,
        string recipient,
        string message)
    {
        throw new NotImplementedException();
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 020");
    }
}