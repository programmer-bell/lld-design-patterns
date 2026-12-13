var editor = new TextEditor();

editor.Insert('A', 1, 1, "Arial", 12, false);
editor.Insert('A', 1, 2, "Arial", 12, false);
editor.Insert('A', 1, 3, "Arial", 12, false);
editor.Insert('B', 1, 4, "Arial", 12, true);

editor.Render();

// CHANGE REQUEST:
// Add more characters and styles without creating a full formatting object for every
// character. The naive Character objects store font, size, and bold state next to
// row and column. Repeated "A Arial 12 normal" characters duplicate formatting
// memory, and changing a shared style would require updating many character objects.

sealed class CharacterCell
{
    public char Symbol { get; }
    public int Row { get; }
    public int Column { get; }
    public string Font { get; }
    public int FontSize { get; }
    public bool Bold { get; }

    public CharacterCell(
        char symbol,
        int row,
        int column,
        string font,
        int fontSize,
        bool bold)
    {
        Symbol = symbol;
        Row = row;
        Column = column;
        Font = font;
        FontSize = fontSize;
        Bold = bold;
    }
}

sealed class TextEditor
{
    private readonly List<CharacterCell> _cells = new();

    public void Insert(
        char symbol,
        int row,
        int column,
        string font,
        int fontSize,
        bool bold)
    {
        _cells.Add(new CharacterCell(symbol, row, column, font, fontSize, bold));
    }

    public void Render()
    {
        foreach (var cell in _cells)
        {
            var style = cell.Bold ? "bold" : "normal";
            Console.WriteLine(
                $"[{cell.Row},{cell.Column}] '{cell.Symbol}' " +
                $"{cell.Font} {cell.FontSize}px {style}");
        }
    }
}
