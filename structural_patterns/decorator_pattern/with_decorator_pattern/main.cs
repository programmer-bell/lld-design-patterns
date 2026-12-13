Console.WriteLine("1. Classic Decorator");
ICoffee espresso = new Espresso();
ICoffee milkEspresso = new MilkDecorator(espresso);
Print(milkEspresso);

Console.WriteLine();
Console.WriteLine("2. Stacked Decorators");
ICoffee deluxe = new CaramelDecorator(
    new MilkDecorator(
        new Espresso()));
Print(deluxe);

Console.WriteLine();
Console.WriteLine("3. Order Sensitivity");
ICoffee milkThenCaramel = new CaramelDecorator(new MilkDecorator(new Espresso()));
ICoffee caramelThenMilk = new MilkDecorator(new CaramelDecorator(new Espresso()));
Print(milkThenCaramel);
Print(caramelThenMilk);

ICoffee discountOutside = new DiscountDecorator(new WhippedCreamDecorator(new Espresso()));
ICoffee discountInside = new WhippedCreamDecorator(new DiscountDecorator(new Espresso()));
Console.WriteLine($"  discount outside cream: {discountOutside.Description} = {discountOutside.Price:C}");
Console.WriteLine($"  discount inside cream:  {discountInside.Description} = {discountInside.Price:C}");

// CHANGE REQUEST HANDLING:
// Add whipped cream as one WhippedCreamDecorator class. Existing base coffees and
// decorators are unchanged; a caller stacks the new extra by wrapping the same ICoffee.

static void Print(ICoffee coffee)
{
    Console.WriteLine($"  {coffee.Description}: {coffee.Price:C}");
}

interface ICoffee
{
    string Description { get; }
    decimal Price { get; }
}

sealed class Espresso : ICoffee
{
    public string Description => "Espresso";
    public decimal Price => 2.50m;
}

sealed class Latte : ICoffee
{
    public string Description => "Latte";
    public decimal Price => 3.50m;
}

abstract class CoffeeDecorator : ICoffee
{
    protected CoffeeDecorator(ICoffee inner)
    {
        Inner = inner;
    }

    protected ICoffee Inner { get; }

    public abstract string Description { get; }
    public abstract decimal Price { get; }
}

sealed class MilkDecorator : CoffeeDecorator
{
    public MilkDecorator(ICoffee inner) : base(inner)
    {
    }

    public override string Description => $"{Inner.Description} + Milk";
    public override decimal Price => Inner.Price + 0.50m;
}

sealed class CaramelDecorator : CoffeeDecorator
{
    public CaramelDecorator(ICoffee inner) : base(inner)
    {
    }

    public override string Description => $"{Inner.Description} + Caramel";
    public override decimal Price => Inner.Price + 0.75m;
}

sealed class WhippedCreamDecorator : CoffeeDecorator
{
    public WhippedCreamDecorator(ICoffee inner) : base(inner)
    {
    }

    public override string Description => $"{Inner.Description} + Whipped cream";
    public override decimal Price => Inner.Price + 0.80m;
}

sealed class DiscountDecorator : CoffeeDecorator
{
    public DiscountDecorator(ICoffee inner) : base(inner)
    {
    }

    public override string Description => $"{Inner.Description} + 10% discount";
    public override decimal Price => Inner.Price * 0.90m;
}
