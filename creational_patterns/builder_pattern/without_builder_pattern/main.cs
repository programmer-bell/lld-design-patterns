Console.WriteLine("HTTP requests - manually assembled");

var getRequest = new HttpRequestSnapshot
{
    Method = "GET",
    Url = "https://api.example.com/users/42",
    Headers = new Dictionary<string, string>
    {
        ["Accept"] = "application/json"
    },
    TimeoutSeconds = 30
};

var postRequest = new HttpRequestSnapshot
{
    Method = "POST",
    Url = "https://api.example.com/users",
    Headers = new Dictionary<string, string>
    {
        ["Accept"] = "application/json",
        ["Content-Type"] = "application/json",
        ["Authorization"] = "Bearer test-token"
    },
    Body = """{"name":"Ada"}""",
    TimeoutSeconds = 30
};

Print(getRequest);
Print(postRequest);

// CHANGE REQUEST:
// Every request must send X-Correlation-Id and use a default timeout of 30 seconds.
// These values must be added to each object initializer and every header dictionary.
// New HttpRequestSnapshot construction in future services will need to remember both
// rules, so one missed location creates inconsistent diagnostics or timeout behavior.

static void Print(HttpRequestSnapshot request)
{
    Console.WriteLine($"{request.Method} {request.Url}");
    foreach (var header in request.Headers)
    {
        Console.WriteLine($"  {header.Key}: {header.Value}");
    }
    if (request.Body is not null)
    {
        Console.WriteLine($"  Body: {request.Body}");
    }
    Console.WriteLine($"  Timeout: {request.TimeoutSeconds}s");
}

sealed class HttpRequestSnapshot
{
    public required string Method { get; init; }
    public required string Url { get; init; }
    public required Dictionary<string, string> Headers { get; init; }
    public string? Body { get; init; }
    public int TimeoutSeconds { get; init; } = 30;
}
