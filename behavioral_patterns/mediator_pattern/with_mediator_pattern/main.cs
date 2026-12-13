Console.WriteLine("1. Interface mediator");
IChatMediator room = new ChatRoom();
var ada = new MediatedChatUser(room, "Ada");
var grace = new MediatedChatUser(room, "Grace");
room.Register(ada);
room.Register(grace);
ada.Send("Hello!");

Console.WriteLine();
Console.WriteLine("2. Event-based mediator");
var eventRoom = new EventChatRoom();
eventRoom.Message += message => Console.WriteLine(
    $"Event inbox received {message.Sender}: {message.Text}");
eventRoom.Send("Ada", "Welcome!");

interface IChatMediator
{
    void Register(IChatParticipant participant);
    void Broadcast(IChatParticipant sender, string message);
}

interface IChatParticipant
{
    string Name { get; }
    void Receive(string sender, string message);
}

sealed class ChatRoom : IChatMediator
{
    private readonly List<IChatParticipant> _participants = new();

    public void Register(IChatParticipant participant) =>
        _participants.Add(participant);

    public void Broadcast(IChatParticipant sender, string message)
    {
        foreach (var participant in _participants)
        {
            if (!ReferenceEquals(participant, sender))
            {
                participant.Receive(sender.Name, message);
            }
        }
    }
}

sealed class MediatedChatUser : IChatParticipant
{
    private readonly IChatMediator _room;
    public string Name { get; }

    public MediatedChatUser(IChatMediator room, string name)
    {
        _room = room;
        Name = name;
    }

    public void Send(string message)
    {
        Console.WriteLine($"{Name}: {message}");
        _room.Broadcast(this, message);
    }

    public void Receive(string sender, string message)
    {
        Console.WriteLine($"  {Name} received from {sender}: {message}");
    }
}

sealed record ChatMessage(string Sender, string Text);

sealed class EventChatRoom
{
    public event Action<ChatMessage>? Message;

    public void Send(string sender, string text)
    {
        Console.WriteLine($"{sender}: {text}");
        Message?.Invoke(new ChatMessage(sender, text));
    }
}
