var originator = new Editor();
var caretaker = new HistoryCaretaker(limit: 3);

originator.Type("Draft");
caretaker.Save(originator.Save());
originator.Type(" changed");
caretaker.Save(originator.Save());
originator.Type(" again");

Console.WriteLine($"Current: {originator.Text}");
originator.Restore(caretaker.Undo());
Console.WriteLine($"Undo 1: {originator.Text}");
originator.Restore(caretaker.Undo());
Console.WriteLine($"Undo 2: {originator.Text}");

interface IEditorMemento
{
    DateTime CreatedAt { get; }
}

sealed class EditorMemento : IEditorMemento
{
    internal string Text { get; }
    public DateTime CreatedAt { get; }

    internal EditorMemento(string text)
    {
        Text = text;
        CreatedAt = DateTime.UtcNow;
    }
}

sealed class Editor
{
    public string Text { get; private set; } = "";

    public void Type(string text)
    {
        Text += text;
    }

    public IEditorMemento Save() => new EditorMemento(Text);

    public void Restore(IEditorMemento? memento)
    {
        if (memento is EditorMemento snapshot)
        {
            Text = snapshot.Text;
        }
    }
}

sealed class HistoryCaretaker
{
    private readonly int _limit;
    private readonly Stack<IEditorMemento> _history = new();

    public HistoryCaretaker(int limit)
    {
        _limit = limit;
    }

    public void Save(IEditorMemento memento)
    {
        _history.Push(memento);
        if (_history.Count > _limit)
        {
            var kept = _history.Reverse().Take(_limit).Reverse().ToArray();
            _history.Clear();
            foreach (var snapshot in kept)
            {
                _history.Push(snapshot);
            }
        }
    }

    public IEditorMemento? Undo()
    {
        return _history.TryPop(out var snapshot) ? snapshot : null;
    }
}
