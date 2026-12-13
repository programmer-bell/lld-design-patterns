var request = new NotificationRequest("Welcome!", "ada@example.com");

Console.WriteLine("1. Simple Factory");
SimpleFactorySend("email", request);
SimpleFactorySend("sms", new NotificationRequest("Your code is 482913", "+1-555-0102"));
SimpleFactorySend("push", new NotificationRequest("A new article is available", "device-42"));

Console.WriteLine();
Console.WriteLine("2. Factory Method");
NotificationSenderFactory[] factoryMethodFactories =
[
    new EmailSenderFactory(),
    new SmsSenderFactory(),
    new PushSenderFactory()
];

foreach (var factory in factoryMethodFactories)
{
    var notification = factory.Channel switch
    {
        "email" => request,
        "sms" => new NotificationRequest("Your code is 482913", "+1-555-0102"),
        _ => new NotificationRequest("A new article is available", "device-42")
    };
    factory.Send(notification);
}

Console.WriteLine();
Console.WriteLine("3. Registry-based Factory");
var registry = new NotificationSenderRegistry();
registry.Register("email", () => new EmailSender());
registry.Register("sms", () => new SmsSender());
registry.Register("push", () => new PushSender());

registry.Send("email", request);
registry.Send("sms", new NotificationRequest("Your code is 482913", "+1-555-0102"));
registry.Send("push", new NotificationRequest("A new article is available", "device-42"));

// CHANGE REQUEST HANDLING:
// To add WhatsApp, add a WhatsAppSender and register a small factory in the registry.
// Existing application code can remain unchanged. The sender choice becomes the one
// place that owns channel construction, while unsupported channels fail explicitly.

static void SimpleFactorySend(string channel, NotificationRequest notification)
{
    NotificationSender sender = SimpleNotificationFactory.Create(channel);
    sender.Send(notification);
}

sealed record NotificationRequest(string Message, string Destination);

interface INotificationSender
{
    void Send(NotificationRequest notification);
}

abstract class NotificationSender : INotificationSender
{
    public void Send(NotificationRequest notification)
    {
        Console.WriteLine($"{ChannelLabel} to {notification.Destination}: {notification.Message}");
    }

    protected abstract string ChannelLabel { get; }
}

sealed class EmailSender : NotificationSender
{
    protected override string ChannelLabel => "EMAIL";
}

sealed class SmsSender : NotificationSender
{
    protected override string ChannelLabel => "SMS";
}

sealed class PushSender : NotificationSender
{
    protected override string ChannelLabel => "PUSH";
}

// --- Simple Factory ---
// The caller asks for a channel name; the factory concentrates construction choices.
static class SimpleNotificationFactory
{
    public static NotificationSender Create(string channel) =>
        channel.ToUpperInvariant() switch
        {
            "EMAIL" => new EmailSender(),
            "SMS" => new SmsSender(),
            "PUSH" => new PushSender(),
            _ => throw new ArgumentException($"Unsupported notification channel: {channel}")
        };
}

// --- Factory Method ---
// Each concrete factory owns the policy for creating one kind of sender.
abstract class NotificationSenderFactory
{
    public abstract string Channel { get; }
    public abstract NotificationSender Create();

    public void Send(NotificationRequest notification)
    {
        Create().Send(notification);
    }
}

sealed class EmailSenderFactory : NotificationSenderFactory
{
    public override string Channel => "email";
    public override NotificationSender Create() => new EmailSender();
}

sealed class SmsSenderFactory : NotificationSenderFactory
{
    public override string Channel => "sms";
    public override NotificationSender Create() => new SmsSender();
}

sealed class PushSenderFactory : NotificationSenderFactory
{
    public override string Channel => "push";
    public override NotificationSender Create() => new PushSender();
}

// --- Registry-based Factory ---
// Registration makes new channel types composable without editing a central switch.
sealed class NotificationSenderRegistry
{
    private readonly Dictionary<string, Func<NotificationSender>> _creators =
        new(StringComparer.OrdinalIgnoreCase);

    public void Register(string channel, Func<NotificationSender> creator)
    {
        _creators.Add(channel, creator);
    }

    public void Send(string channel, NotificationRequest notification)
    {
        if (!_creators.TryGetValue(channel, out var creator))
        {
            throw new ArgumentException($"Unsupported notification channel: {channel}");
        }

        creator().Send(notification);
    }
}
