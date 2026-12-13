var editor = new Editor();
editor.Text = "Draft";
editor.Save("file.txt");

editor.Text = "Draft changed";
Console.WriteLine(editor.Text);
editor.RestoreLast();
Console.WriteLine(editor.Text);

// CHANGE REQUEST:
// Keep only the latest three snapshots and prevent callers from modifying snapshot
// state. The naive editor stores and returns mutable state directly.

sealed class Editor
{
    private readonly Stack<(string Text, string FileName)> _history = new();
    public string Text { get; set; } = "";

    public void Save(string fileName)
    {
        _history.Push((Text, fileName));
    }

    public void RestoreLast()
    {
        if (_history.TryPop(out var snapshot))
        {
            Text = snapshot.Text;
        }
    }
}
