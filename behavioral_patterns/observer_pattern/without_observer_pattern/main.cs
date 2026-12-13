var stock = new StockTracker();

stock.AddDisplay("Dashboard");
stock.AddEmail("trader@example.com");
stock.SetPrice("MSFT", 420m);
stock.SetPrice("MSFT", 425m);

// CHANGE REQUEST:
// Let subscribers register and leave independently without StockTracker knowing
// dashboard, email, and audit classes. The current setter would need a new call
// for every observer, and removing or adding one requires editing StockTracker.

sealed class StockTracker
{
    private readonly List<string> _displays = new();
    private readonly List<string> _emails = new();

    public void AddDisplay(string name) => _displays.Add(name);
    public void AddEmail(string address) => _emails.Add(address);

    public void SetPrice(string symbol, decimal price)
    {
        Console.WriteLine($"Price update: {symbol} = {price:C}");
        foreach (var display in _displays)
        {
            Console.WriteLine($"Display {display}: {symbol} is {price:C}");
        }
        foreach (var email in _emails)
        {
            Console.WriteLine($"Email {email}: {symbol} is {price:C}");
        }
    }
}
