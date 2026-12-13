Console.WriteLine("1. Virtual Proxy");
IDocument virtualDocument = new VirtualDocumentProxy("annual-report.pdf");
Console.WriteLine("document created; contents not loaded");
Console.WriteLine(virtualDocument.Load());

Console.WriteLine();
Console.WriteLine("2. Protection Proxy");
var protection = new ProtectionDocumentProxy(
    new RealDocument("payroll.pdf"),
    allowedRoles: new[] { "Manager" },
    currentRole: "Employee");
Console.WriteLine(protection.Load());

Console.WriteLine();
Console.WriteLine("3. Caching Proxy");
var caching = new CachingDocumentProxy(new RealDocument("annual-report.pdf"));
Console.WriteLine(caching.Load());
Console.WriteLine(caching.Load());
Console.WriteLine($"cache entries: {caching.CacheCount}");

Console.WriteLine();
Console.WriteLine("4. Logging Proxy");
var logging = new LoggingDocumentProxy(
    new RealDocument("draft.md"),
    message => Console.WriteLine($"AUDIT: {message}"));
Console.WriteLine(logging.Load());

// CHANGE REQUEST HANDLING:
// The real loader implements IDocument and stays focused on disk access. Proxies
// compose around that interface to add laziness, authorization, cache reuse, or
// audit messages without changing callers or the real document implementation.

interface IDocument
{
    string Load();
}

sealed class RealDocument : IDocument
{
    private readonly string _documentId;

    public RealDocument(string documentId)
    {
        _documentId = documentId;
    }

    public string Load()
    {
        Console.WriteLine($"Disk load: {_documentId}");
        return $"Contents of {_documentId}";
    }
}

// --- Virtual Proxy ---
// The real document is created only when Load is first called.
sealed class VirtualDocumentProxy : IDocument
{
    private readonly string _documentId;
    private RealDocument? _realDocument;

    public VirtualDocumentProxy(string documentId)
    {
        _documentId = documentId;
    }

    public string Load()
    {
        _realDocument ??= new RealDocument(_documentId);
        return _realDocument.Load();
    }
}

// --- Protection Proxy ---
// Authorization is checked before the real loader is allowed to run.
sealed class ProtectionDocumentProxy : IDocument
{
    private readonly IDocument _inner;
    private readonly HashSet<string> _allowedRoles;
    private readonly string _currentRole;

    public ProtectionDocumentProxy(
        IDocument inner,
        IEnumerable<string> allowedRoles,
        string currentRole)
    {
        _inner = inner;
        _allowedRoles = new HashSet<string>(allowedRoles, StringComparer.OrdinalIgnoreCase);
        _currentRole = currentRole;
    }

    public string Load()
    {
        if (!_allowedRoles.Contains(_currentRole))
        {
            return $"Access denied for role {_currentRole}";
        }

        return _inner.Load();
    }
}

// --- Caching Proxy ---
// The first load is delegated; later identical loads return the cached content.
sealed class CachingDocumentProxy : IDocument
{
    private readonly IDocument _inner;
    private readonly Dictionary<string, string> _cache = new();
    private readonly string _documentId;

    public CachingDocumentProxy(RealDocument inner)
    {
        _inner = inner;
        _documentId = "annual-report.pdf";
    }

    public int CacheCount => _cache.Count;

    public string Load()
    {
        if (_cache.TryGetValue(_documentId, out var cached))
        {
            Console.WriteLine($"Cache hit: {_documentId}");
            return cached;
        }

        var content = _inner.Load();
        _cache[_documentId] = content;
        return content;
    }
}

// --- Logging Proxy ---
// The proxy records successful load calls without changing real loading behavior.
sealed class LoggingDocumentProxy : IDocument
{
    private readonly IDocument _inner;
    private readonly Action<string> _log;

    public LoggingDocumentProxy(IDocument inner, Action<string> log)
    {
        _inner = inner;
        _log = log;
    }

    public string Load()
    {
        _log("Document load requested");
        var content = _inner.Load();
        _log("Document load completed");
        return content;
    }
}
