var checkout = new Checkout(new MemberDiscountStrategy());

Console.WriteLine("1. Interface-based strategies");
Console.WriteLine($"Member: {checkout.Calculate(100m):C}");
checkout.SetStrategy(new RegularDiscountStrategy());
Console.WriteLine($"Regular: {checkout.Calculate(100m):C}");
checkout.SetStrategy(new SeasonalDiscountStrategy());
Console.WriteLine($"Seasonal: {checkout.Calculate(100m):C}");

Console.WriteLine();
Console.WriteLine("2. Func delegate strategies");
Func<decimal, decimal> memberDelegate = subtotal => subtotal * 0.90m;
Func<decimal, decimal> campaignDelegate = subtotal => subtotal - 10m;
Console.WriteLine($"Member delegate: {memberDelegate(100m):C}");
Console.WriteLine($"Campaign delegate: {campaignDelegate(100m):C}");

// CHANGE REQUEST HANDLING:
// A new campaign is an isolated strategy or delegate. Checkout retains the current
// interface and caller code can replace or combine policies without editing a switch.

interface IDiscountStrategy
{
    decimal Calculate(decimal subtotal);
}

sealed class RegularDiscountStrategy : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) => subtotal;
}

sealed class MemberDiscountStrategy : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) => subtotal * 0.90m;
}

sealed class SeasonalDiscountStrategy : IDiscountStrategy
{
    public decimal Calculate(decimal subtotal) => subtotal * 0.85m;
}

sealed class Checkout
{
    private IDiscountStrategy _strategy;

    public Checkout(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public decimal Calculate(decimal subtotal) =>
        _strategy.Calculate(subtotal);
}
