var ada = new ChatUser("Ada");
var grace = new ChatUser("Grace");
ada.Peers.Add(grace);
grace.Peers.Add(ada);

ada.Send("Hello!");

// CHANGE REQUEST:
// Add presence and private groups. Direct peer lists require every user to know
// every peer and update all connections when membership changes.

sealed class ChatUser
{
    public string Name { get; }
    public List<ChatUser> Peers { get; } = new();

    public ChatUser(string name) => Name = name;

    public void Send(string message)
    {
        Console.WriteLine($"{Name}: {message}");
        foreach (var peer in Peers)
        {
            Console.WriteLine($"  {peer.Name} received: {message}");
        }
    }
}
