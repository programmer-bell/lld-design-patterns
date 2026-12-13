Console.WriteLine("Document loading - direct access");

var loader = new DocumentLoader();
Console.WriteLine(loader.Load("annual-report.pdf"));
Console.WriteLine(loader.Load("payroll.pdf"));
Console.WriteLine(loader.Load("annual-report.pdf"));

// CHANGE REQUEST:
// Add lazy loading, role-based access, caching, and an audit trail without repeating
// those concerns in every caller. The direct loader currently loads immediately,
// permits every role, downloads the same document repeatedly, and logs no access.
// Adding each concern here would require every service that uses the loader to copy
// authorization and cache checks.

sealed class DocumentLoader
{
    public string Load(string documentId)
    {
        Console.WriteLine($"Disk load: {documentId}");
        return $"Contents of {documentId}";
    }
}
