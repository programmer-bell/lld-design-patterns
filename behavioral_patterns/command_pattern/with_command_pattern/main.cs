var editor = new TextEditor();
var invoker = new CommandInvoker();

Console.WriteLine("Undo/redo");
invoker.Execute(new InsertCommand(editor, "Hello"));
invoker.Execute(new InsertCommand(editor, " world"));
Console.WriteLine(editor.Text);
invoker.Undo();
Console.WriteLine(editor.Text);
invoker.Redo();
Console.WriteLine(editor.Text);

Console.WriteLine();
Console.WriteLine("Macro command");
var macro = new MacroCommand(
    new InsertCommand(editor, "!"),
    new InsertCommand(editor, "?"));
invoker.Execute(macro);
Console.WriteLine(editor.Text);
invoker.Undo();
Console.WriteLine(editor.Text);

Console.WriteLine();
Console.WriteLine("Command queue");
var queue = new CommandQueue();
queue.Enqueue(new InsertCommand(editor, " queued"));
queue.Enqueue(new InsertCommand(editor, " text"));
queue.Run();
Console.WriteLine(editor.Text);

interface ICommand
{
    void Execute();
    void Undo();
}

sealed class TextEditor
{
    public string Text { get; set; } = "";
}

sealed class InsertCommand : ICommand
{
    private readonly TextEditor _editor;
    private readonly string _text;

    public InsertCommand(TextEditor editor, string text)
    {
        _editor = editor;
        _text = text;
    }

    public void Execute() => _editor.Text += _text;
    public void Undo() => _editor.Text =
        _editor.Text.EndsWith(_text, StringComparison.Ordinal)
            ? _editor.Text[..^_text.Length]
            : _editor.Text;
}

sealed class MacroCommand : ICommand
{
    private readonly IReadOnlyList<ICommand> _commands;

    public MacroCommand(params ICommand[] commands)
    {
        _commands = commands;
    }

    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }

    public void Undo()
    {
        foreach (var command in _commands.Reverse())
        {
            command.Undo();
        }
    }
}

sealed class CommandInvoker
{
    private readonly Stack<ICommand> _undo = new();
    private readonly Stack<ICommand> _redo = new();

    public void Execute(ICommand command)
    {
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public void Undo()
    {
        if (_undo.TryPop(out var command))
        {
            command.Undo();
            _redo.Push(command);
        }
    }

    public void Redo()
    {
        if (_redo.TryPop(out var command))
        {
            command.Execute();
            _undo.Push(command);
        }
    }
}

sealed class CommandQueue
{
    private readonly Queue<ICommand> _commands = new();

    public void Enqueue(ICommand command) => _commands.Enqueue(command);

    public void Run()
    {
        while (_commands.TryDequeue(out var command))
        {
            command.Execute();
        }
    }
}
