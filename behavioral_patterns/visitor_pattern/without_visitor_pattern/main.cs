IShape[] shapes =
[
    new Circle(10),
    new Rectangle(4, 6)
];

var tax = new TaxCalculator();
foreach (var shape in shapes)
{
    Console.WriteLine($"{shape.GetType().Name}: tax {tax.Calculate(shape):C}");
}

// CHANGE REQUEST:
// Add SVG export or perimeter calculation. The switch or type checks must be edited
// for every operation and every shape, spreading shape knowledge across classes.

interface IShape { }
sealed record Circle(double Radius) : IShape;
sealed record Rectangle(double Width, double Height) : IShape;

sealed class TaxCalculator
{
    public decimal Calculate(IShape shape) =>
        shape switch
        {
            Circle circle => (decimal)(Math.PI * circle.Radius * circle.Radius * 0.08),
            Rectangle rectangle => (decimal)(rectangle.Width * rectangle.Height * 0.08),
            _ => throw new ArgumentException("Unknown shape")
        };
}
