Console.WriteLine("File system - separate file and folder handling");

var root = new FolderEntry("src");
var readme = new FileEntry("README.md", 120);
var program = new FileEntry("Program.cs", 800);
var nested = new FolderEntry("models");
nested.Files.Add(new FileEntry("User.cs", 450));
nested.Files.Add(new FileEntry("Order.cs", 620));

root.Files.Add(readme);
root.Files.Add(program);
root.Subfolders.Add(nested);

PrintFolder(root);

// CHANGE REQUEST:
// Add recursive total size and tree rendering to callers. The current code requires
// separately knowing FolderEntry versus FileEntry and recursively branching in every
// operation. Adding a directory or file operation means updating multiple caller loops.

static void PrintFolder(FolderEntry folder)
{
    var total = 0;
    foreach (var file in folder.Files)
    {
        Console.WriteLine($"  file: {file.Name} ({file.SizeBytes} bytes)");
        total += file.SizeBytes;
    }

    foreach (var subfolder in folder.Subfolders)
    {
        Console.WriteLine($"  folder: {subfolder.Name}");
        foreach (var file in subfolder.Files)
        {
            Console.WriteLine($"    file: {file.Name} ({file.SizeBytes} bytes)");
            total += file.SizeBytes;
        }
    }

    Console.WriteLine($"folder: {folder.Name}, direct + nested size: {total} bytes");
}

sealed class FileEntry
{
    public FileEntry(string name, int sizeBytes)
    {
        Name = name;
        SizeBytes = sizeBytes;
    }

    public string Name { get; }
    public int SizeBytes { get; }
}

sealed class FolderEntry
{
    public FolderEntry(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public List<FileEntry> Files { get; } = new();
    public List<FolderEntry> Subfolders { get; } = new();
}
