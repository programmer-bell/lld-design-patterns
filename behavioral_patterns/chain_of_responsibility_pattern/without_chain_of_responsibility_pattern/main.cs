Console.WriteLine("Support ticket escalation - direct routing");
Resolve(new Ticket("billing", 1));
Resolve(new Ticket("technical", 3));
Resolve(new Ticket("security", 5));

// CHANGE REQUEST:
// Add fraud and compliance handlers and let handlers stop or pass tickets.
// Direct if-else routing requires adding branches and deciding the next check in
// one place, making escalation order and stopping rules harder to evolve.

static void Resolve(Ticket ticket)
{
    if (ticket.Category == "billing")
    {
        Console.WriteLine($"{ticket.Category}: Tier 1 support resolved");
    }
    else if (ticket.Category == "technical")
    {
        Console.WriteLine($"{ticket.Category}: Tier 2 support resolved");
    }
    else
    {
        Console.WriteLine($"{ticket.Category}: Security team resolved");
    }
}

sealed record Ticket(string Category, int Severity);
