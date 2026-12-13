var editor = new TextEditor();
editor.Insert("Hello");
editor.Insert(" world");
Console.WriteLine(editor.Text);
editor.Text = "Hello";

// CHANGE REQUEST:
// Add undo, redo, macros, and deferred command execution. Direct TextEditor methods
// cannot remember each operation or replay a named sequence. Callers must recreate
// reverse changes manually and queueing needs application-specific code.

sealed class TextEditor
{
    public string Text { get; set; } = "";
    public void Insert(string text) => Text += text;
}
