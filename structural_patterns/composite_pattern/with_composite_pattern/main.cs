var root = new TransparentFolder("src");
root.Add(new TransparentFile("README.md", 120));
root.Add(new TransparentFile("Program.cs", 800));

var models = new TransparentFolder("models");
models.Add(new TransparentFile("User.cs", 450));
models.Add(new TransparentFile("Order.cs", 620));
root.Add(models);

Console.WriteLine("1. Transparent Design");
PrintTransparent(root, "");
Console.WriteLine($"total: {root.GetSize()} bytes");

Console.WriteLine();
Console.WriteLine("2. Safe Design");
var safeRoot = new SafeFolder("src");
safeRoot.Add(new SafeFile("README.md", 120));
safeRoot.Add(new SafeFile("Program.cs", 800));

var safeModels = new SafeFolder("models");
safeModels.Add(new SafeFile("User.cs", 450));
safeModels.Add(new SafeFile("Order.cs", 620));
safeRoot.Add(safeModels);

PrintSafe(safeRoot, "");
Console.WriteLine($"total: {safeRoot.GetSize()} bytes");

// CHANGE REQUEST HANDLING:
// New file and folder operations recurse through the shared entry interface. Callers
// render or measure a tree without separate file/folder loops. The safe design keeps
// child operations on SafeFolder, while the transparent design exposes the same API
// on every node and defaults leaf child operations where needed.

static void PrintTransparent(ITransparentEntry entry, string indent)
{
    Console.WriteLine($"{indent}{entry.Name}: {entry.GetSize()} bytes");
    foreach (var child in entry.Children)
    {
        PrintTransparent(child, indent + "  ");
    }
}

static void PrintSafe(SafeEntry entry, string indent)
{
    Console.WriteLine($"{indent}{entry.Name}: {entry.GetSize()} bytes");
    if (entry is SafeFolder folder)
    {
        foreach (var child in folder.Children)
        {
            PrintSafe(child, indent + "  ");
        }
    }
}

// --- Transparent Design ---
// Files and folders implement the same interface, including a child collection.
interface ITransparentEntry
{
    string Name { get; }
    IReadOnlyList<ITransparentEntry> Children { get; }
    int GetSize();
    void Add(ITransparentEntry entry);
    void Remove(ITransparentEntry entry);
}

sealed class TransparentFile : ITransparentEntry
{
    private readonly int _size;

    public TransparentFile(string name, int size)
    {
        Name = name;
        _size = size;
    }

    public string Name { get; }
    public IReadOnlyList<ITransparentEntry> Children => Array.Empty<ITransparentEntry>();
    public int GetSize() => _size;

    public void Add(ITransparentEntry entry)
    {
        throw new InvalidOperationException("Cannot add a child to a file.");
    }

    public void Remove(ITransparentEntry entry)
    {
        throw new InvalidOperationException("Cannot remove a child from a file.");
    }
}

sealed class TransparentFolder : ITransparentEntry
{
    private readonly List<ITransparentEntry> _children = new();

    public TransparentFolder(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public IReadOnlyList<ITransparentEntry> Children => _children;

    public int GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }

    public void Add(ITransparentEntry entry)
    {
        _children.Add(entry);
    }

    public void Remove(ITransparentEntry entry)
    {
        _children.Remove(entry);
    }
}

// --- Safe Design ---
// The shared interface contains only operations valid for every node.
abstract class SafeEntry
{
    protected SafeEntry(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public abstract int GetSize();
}

sealed class SafeFile : SafeEntry
{
    private readonly int _size;

    public SafeFile(string name, int size) : base(name)
    {
        _size = size;
    }

    public override int GetSize() => _size;
}

sealed class SafeFolder : SafeEntry
{
    private readonly List<SafeEntry> _children = new();

    public SafeFolder(string name) : base(name)
    {
    }

    public IReadOnlyList<SafeEntry> Children => _children;

    public override int GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }

    public void Add(SafeEntry entry)
    {
        _children.Add(entry);
    }

    public void Remove(SafeEntry entry)
    {
        _children.Remove(entry);
    }
}
