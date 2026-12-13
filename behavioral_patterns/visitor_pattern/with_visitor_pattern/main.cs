IVisitableShape[] shapes =
[
    new VisitableCircle(10),
    new VisitableRectangle(4, 6)
];

Console.WriteLine("1. Double dispatch");
var taxVisitor = new TaxVisitor();
foreach (var shape in shapes)
{
    Console.WriteLine($"{shape.GetType().Name}: tax {shape.Accept(taxVisitor):C}");
}

Console.WriteLine();
Console.WriteLine("2. C# pattern matching");
IShapeAlternative[] alternatives =
[
    new CircleAlternative(10),
    new RectangleAlternative(4, 6)
];
foreach (var shape in alternatives)
{
    Console.WriteLine($"{shape.GetType().Name}: area {AlternativeArea.Calculate(shape):F2}");
}

interface IVisitableShape
{
    decimal Accept(IShapeVisitor visitor);
}

interface IShapeVisitor
{
    decimal VisitCircle(VisitableCircle circle);
    decimal VisitRectangle(VisitableRectangle rectangle);
}

sealed record VisitableCircle(double Radius) : IVisitableShape
{
    public decimal Accept(IShapeVisitor visitor) => visitor.VisitCircle(this);
}

sealed record VisitableRectangle(double Width, double Height) : IVisitableShape
{
    public decimal Accept(IShapeVisitor visitor) => visitor.VisitRectangle(this);
}

sealed class TaxVisitor : IShapeVisitor
{
    public decimal VisitCircle(VisitableCircle circle) =>
        (decimal)(Math.PI * circle.Radius * circle.Radius * 0.08);

    public decimal VisitRectangle(VisitableRectangle rectangle) =>
        (decimal)(rectangle.Width * rectangle.Height * 0.08);
}

interface IShapeAlternative { }
sealed record CircleAlternative(double Radius) : IShapeAlternative;
sealed record RectangleAlternative(double Width, double Height) : IShapeAlternative;

static class AlternativeArea
{
    public static double Calculate(IShapeAlternative shape) =>
        shape switch
        {
            CircleAlternative circle => Math.PI * circle.Radius * circle.Radius,
            RectangleAlternative rectangle => rectangle.Width * rectangle.Height,
            _ => throw new ArgumentException("Unknown shape")
        };
}
