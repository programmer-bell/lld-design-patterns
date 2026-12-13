Console.WriteLine("CSV export");
ExportCsv(new[] { "Ada", "Grace" });
Console.WriteLine("JSON export");
ExportJson(new[] { "Ada", "Grace" });

static void ExportCsv(IEnumerable<string> names)
{
    Console.WriteLine("Validate");
    Console.WriteLine("name");
    foreach (var name in names) Console.WriteLine(name);
    Console.WriteLine("Notify");
}

static void ExportJson(IEnumerable<string> names)
{
    Console.WriteLine("Validate");
    Console.WriteLine("[");
    foreach (var name in names) Console.WriteLine($"  \"{name}\"");
    Console.WriteLine("]");
    Console.WriteLine("Notify");
}
