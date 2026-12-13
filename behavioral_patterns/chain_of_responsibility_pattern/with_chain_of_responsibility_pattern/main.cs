var tier1 = new Tier1Handler();
var tier2 = new Tier2Handler();
var security = new SecurityHandler();
tier1.SetNext(tier2).SetNext(security);

Console.WriteLine("1. Classic chain");
tier1.Handle(new Ticket("billing", 1));
tier1.Handle(new Ticket("technical", 3));
tier1.Handle(new Ticket("security", 5));

Console.WriteLine();
Console.WriteLine("2. Middleware-style delegates");
Func<Ticket, bool> fallback = ticket =>
{
    Console.WriteLine($"{ticket.Category}: fallback resolved");
    return true;
};
Func<Ticket, bool> securityMiddleware = ticket =>
{
    if (ticket.Category == "security")
    {
        Console.WriteLine("security: middleware security resolved");
        return true;
    }
    return fallback(ticket);
};
Func<Ticket, bool> technicalMiddleware = ticket =>
{
    if (ticket.Category == "technical")
    {
        Console.WriteLine("technical: middleware tier 2 resolved");
        return true;
    }
    return securityMiddleware(ticket);
};
Func<Ticket, bool> billingMiddleware = ticket =>
{
    if (ticket.Category == "billing")
    {
        Console.WriteLine("billing: middleware tier 1 resolved");
        return true;
    }
    return technicalMiddleware(ticket);
};

billingMiddleware(new Ticket("billing", 1));
billingMiddleware(new Ticket("technical", 3));
billingMiddleware(new Ticket("security", 5));

interface ITicketHandler
{
    void Handle(Ticket ticket);
}

sealed record Ticket(string Category, int Severity);

abstract class TicketHandler : ITicketHandler
{
    private TicketHandler? _next;

    public TicketHandler SetNext(TicketHandler next)
    {
        _next = next;
        return next;
    }

    public void Handle(Ticket ticket)
    {
        if (!TryHandle(ticket) && _next is not null)
        {
            _next.Handle(ticket);
        }
    }

    protected abstract bool TryHandle(Ticket ticket);
}

sealed class Tier1Handler : TicketHandler
{
    protected override bool TryHandle(Ticket ticket)
    {
        if (ticket.Category != "billing") return false;
        Console.WriteLine("billing: Tier 1 support resolved");
        return true;
    }
}

sealed class Tier2Handler : TicketHandler
{
    protected override bool TryHandle(Ticket ticket)
    {
        if (ticket.Category != "technical") return false;
        Console.WriteLine("technical: Tier 2 support resolved");
        return true;
    }
}

sealed class SecurityHandler : TicketHandler
{
    protected override bool TryHandle(Ticket ticket)
    {
        if (ticket.Category != "security") return false;
        Console.WriteLine("security: Security team resolved");
        return true;
    }
}
