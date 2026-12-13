var sender = new NotificationService();

Console.WriteLine("Notification service - first implementation");
sender.Send("email", "Welcome!", "ada@example.com");
sender.Send("sms", "Your code is 482913", "+1-555-0102");
sender.Send("push", "A new article is available", "device-42");

Console.WriteLine();

// CHANGE REQUEST:
// Add a WhatsApp notification channel. This requires editing NotificationService.Send,
// adding an else-if branch, creating one more transport-specific method, and updating
// every caller's type handling. The switch is also likely to grow in other classes,
// so a missed branch or spelling mismatch can silently route to the wrong behavior.
sealed class NotificationService
{
    public void Send(string channel, string message, string destination)
    {
        if (channel.Equals("email", StringComparison.OrdinalIgnoreCase))
        {
            SendEmail(message, destination);
        }
        else if (channel.Equals("sms", StringComparison.OrdinalIgnoreCase))
        {
            SendSms(message, destination);
        }
        else if (channel.Equals("push", StringComparison.OrdinalIgnoreCase))
        {
            SendPush(message, destination);
        }
        else
        {
            throw new ArgumentException($"Unsupported notification channel: {channel}");
        }
    }

    private static void SendEmail(string message, string destination)
    {
        Console.WriteLine($"EMAIL to {destination}: {message}");
    }

    private static void SendSms(string message, string destination)
    {
        Console.WriteLine($"SMS to {destination}: {message}");
    }

    private static void SendPush(string message, string destination)
    {
        Console.WriteLine($"PUSH to {destination}: {message}");
    }
}
