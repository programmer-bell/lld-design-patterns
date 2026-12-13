var names = new[] { "Ada", "Grace" };

Console.WriteLine("1. Abstract steps");
new CsvExporter().Export(names);
new JsonExporter().Export(names);

Console.WriteLine();
Console.WriteLine("2. Hook");
new CsvExporter(addHeader: false).Export(names);

Console.WriteLine();
Console.WriteLine("3. Delegate alternative");
Export(names,
    rows => Console.WriteLine(string.Join(",", rows)),
    () => Console.WriteLine("DELTA"));

static void Export(
    IEnumerable<string> names,
    Action<IEnumerable<string>> write,
    Action notify)
{
    var rows = names.ToArray();
    if (rows.Length == 0) throw new ArgumentException("No rows");
    write(rows);
    notify();
}

abstract class DataExporter
{
    public void Export(IEnumerable<string> names)
    {
        Validate(names);
        WriteHeader();
        foreach (var name in names)
        {
            WriteRow(name);
        }
        WriteFooter();
        Notify();
    }

    protected virtual void Validate(IEnumerable<string> names)
    {
        if (!names.Any()) throw new ArgumentException("No rows");
    }

    protected abstract void WriteHeader();
    protected abstract void WriteRow(string name);
    protected virtual void WriteFooter() { }
    protected virtual void Notify() =>
        Console.WriteLine("Export notified");
}

sealed class CsvExporter : DataExporter
{
    private readonly bool _addHeader;

    public CsvExporter(bool addHeader = true) => _addHeader = addHeader;

    protected override void WriteHeader()
    {
        if (_addHeader) Console.WriteLine("name");
    }

    protected override void WriteRow(string name) =>
        Console.WriteLine(name);
}

sealed class JsonExporter : DataExporter
{
    protected override void WriteHeader() => Console.WriteLine("[");
    protected override void WriteRow(string name) =>
        Console.WriteLine($"  \"{name}\"");
    protected override void WriteFooter() => Console.WriteLine("]");
}
