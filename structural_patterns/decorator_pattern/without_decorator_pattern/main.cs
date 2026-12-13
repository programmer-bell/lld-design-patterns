Console.WriteLine("Coffee order - fixed combinations");

var espresso = new CoffeeOrder("Espresso", 2.50m);
var milkCoffee = new CoffeeOrder("Espresso", 2.50m);
milkCoffee.Extras.Add("Milk");
var caramelExtra = new CoffeeOrder("Espresso", 2.50m);
caramelExtra.Extras.Add("Milk");
caramelExtra.Extras.Add("Caramel");

Console.WriteLine(espresso.Describe());
Console.WriteLine(milkCoffee.Describe());
Console.WriteLine(caramelExtra.Describe());

// CHANGE REQUEST:
// Add whipped cream and keep per-extra prices and descriptions in reusable pieces.
// The current Extras list accepts arbitrary text and hard-coded price logic would
// need an if-chain or switch in CoffeeOrder.Describe. Every new extra or combination
// could require editing that method, and duplicate combinations may drift from
// the price rules used elsewhere.

sealed class CoffeeOrder
{
    public string BaseName { get; }
    public decimal BasePrice { get; }
    public List<string> Extras { get; } = new();

    public CoffeeOrder(string baseName, decimal basePrice)
    {
        BaseName = baseName;
        BasePrice = basePrice;
    }

    public string Describe()
    {
        var price = BasePrice;
        var name = BaseName;

        foreach (var extra in Extras)
        {
            name += $" + {extra}";
            price += extra switch
            {
                "Milk" => 0.50m,
                "Caramel" => 0.75m,
                _ => 0m
            };
        }

        return $"{name}: {price:C}";
    }
}
