var context = new ExpressionContext();
context.Set("base", 100);
context.Set("bonus", 20);

IExpression expression = new AddExpression(
    new VariableExpression("base"),
    new MultiplyExpression(
        new VariableExpression("bonus"),
        new NumberExpression(2)));

Console.WriteLine($"base + bonus * 2 = {expression.Interpret(context)}");

IExpression parenthesized = new MultiplyExpression(
    new AddExpression(
        new VariableExpression("base"),
        new VariableExpression("bonus")),
    new NumberExpression(2));
Console.WriteLine($"(base + bonus) * 2 = {parenthesized.Interpret(context)}");

interface IExpression
{
    int Interpret(ExpressionContext context);
}

sealed class ExpressionContext
{
    private readonly Dictionary<string, int> _variables = new();

    public void Set(string name, int value) => _variables[name] = value;

    public int Get(string name) =>
        _variables.TryGetValue(name, out var value)
            ? value
            : throw new ArgumentException($"Unknown variable: {name}");
}

sealed class NumberExpression : IExpression
{
    private readonly int _number;

    public NumberExpression(int number) => _number = number;

    public int Interpret(ExpressionContext context) => _number;
}

sealed class VariableExpression : IExpression
{
    private readonly string _name;

    public VariableExpression(string name) => _name = name;

    public int Interpret(ExpressionContext context) => context.Get(_name);
}

sealed class AddExpression : IExpression
{
    private readonly IExpression _left;
    private readonly IExpression _right;

    public AddExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public int Interpret(ExpressionContext context) =>
        _left.Interpret(context) + _right.Interpret(context);
}

sealed class MultiplyExpression : IExpression
{
    private readonly IExpression _left;
    private readonly IExpression _right;

    public MultiplyExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public int Interpret(ExpressionContext context) =>
        _left.Interpret(context) * _right.Interpret(context);
}
