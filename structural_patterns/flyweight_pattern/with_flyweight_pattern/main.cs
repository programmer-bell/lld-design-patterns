var styles = new CharacterStyleFactory();
var document = new TextDocument();

document.Insert('A', 1, 1, styles.Get("Arial", 12, false));
document.Insert('A', 1, 2, styles.Get("Arial", 12, false));
document.Insert('A', 1, 3, styles.Get("Arial", 12, false));
document.Insert('B', 1, 4, styles.Get("Arial", 12, true));

Console.WriteLine("Intrinsic state vs extrinsic state");
document.Render();
Console.WriteLine($"shared style objects: {styles.Count}");
Console.WriteLine($"first and third style shared: " +
    $"{ReferenceEquals(document.GetStyle(0), document.GetStyle(1))}");

Console.WriteLine();
Console.WriteLine("Flyweight factory");
var first = styles.Get("Arial", 12, false);
var second = styles.Get("Arial", 12, false);
var bold = styles.Get("Arial", 12, true);
Console.WriteLine($"same normal style: {ReferenceEquals(first, second)}");
Console.WriteLine($"same bold style: {ReferenceEquals(bold, styles.Get("Arial", 12, true))}");

// CHANGE REQUEST HANDLING:
// Add a new italic or 16px style through CharacterStyleFactory. It returns a
// reusable intrinsic style object keyed by font, size, and bold state. Row and
// column remain extrinsic in CharacterGlyph, so one style can serve many positions
// without copying formatting state.

sealed record CharacterStyle(string Font, int FontSize, bool Bold);

interface ICharacterFlyweight
{
    void Render(char symbol, int row, int column);
}

sealed class CharacterGlyph : ICharacterFlyweight
{
    private readonly CharacterStyle _style;

    public CharacterGlyph(CharacterStyle style)
    {
        _style = style;
    }

    public void Render(char symbol, int row, int column)
    {
        var style = _style.Bold ? "bold" : "normal";
        Console.WriteLine(
            $"[{row},{column}] '{symbol}' " +
            $"{_style.Font} {_style.FontSize}px {style}");
    }
}

sealed class CharacterStyleFactory
{
    private readonly Dictionary<CharacterStyle, ICharacterFlyweight> _flyweights = new();

    public int Count => _flyweights.Count;

    public ICharacterFlyweight Get(string font, int fontSize, bool bold)
    {
        var style = new CharacterStyle(font, fontSize, bold);
        if (!_flyweights.TryGetValue(style, out var flyweight))
        {
            flyweight = new CharacterGlyph(style);
            _flyweights.Add(style, flyweight);
        }

        return flyweight;
    }
}

sealed record CharacterPosition(char Symbol, int Row, int Column, ICharacterFlyweight Style);

sealed class TextDocument
{
    private readonly List<CharacterPosition> _positions = new();

    public void Insert(
        char symbol,
        int row,
        int column,
        ICharacterFlyweight style)
    {
        _positions.Add(new CharacterPosition(symbol, row, column, style));
    }

    public ICharacterFlyweight GetStyle(int index) =>
        _positions[index].Style;

    public void Render()
    {
        foreach (var position in _positions)
        {
            position.Style.Render(position.Symbol, position.Row, position.Column);
        }
    }
}
