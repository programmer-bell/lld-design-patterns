var variables = new Dictionary<string, int>
{
    ["base"] = 100,
    ["bonus"] = 20
};

Console.WriteLine("Naive arithmetic");
Console.WriteLine(Evaluate("base + bonus * 2", variables));

// CHANGE REQUEST:
// Parse nested expressions and parentheses without duplicating grammar logic.
// String splitting in this implementation cannot represent precedence or reusable
// subexpressions and silently produces incorrect results for new operators.

static int Evaluate(string expression, IReadOnlyDictionary<string, int> variables)
{
    var parts = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return parts[1] == "+"
        ? variables[parts[0]] + variables[parts[2]] * 2
        : throw new ArgumentException("Unsupported expression");
}
