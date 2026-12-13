Console.WriteLine("1. Classic Builder with Director");
var classicBuilder = new ClassicHttpRequestBuilder();
var director = new HttpRequestDirector(classicBuilder);
Print(director.BuildGet("https://api.example.com/users/42"));
Print(director.BuildAuthenticatedPost(
    "https://api.example.com/users",
    "Bearer test-token",
    """{"name":"Ada"}"""));

Console.WriteLine();
Console.WriteLine("2. Fluent Builder");
var fluentGet = new FluentHttpRequestBuilder()
    .ForUrl("https://api.example.com/users/42")
    .WithMethod("GET")
    .Build();

var fluentPost = new FluentHttpRequestBuilder()
    .ForUrl("https://api.example.com/users")
    .WithMethod("POST")
    .WithHeader("Authorization", "Bearer test-token")
    .WithHeader("Content-Type", "application/json")
    .WithBody("""{"name":"Ada"}""")
    .Build();

Print(fluentGet);
Print(fluentPost);

Console.WriteLine();
Console.WriteLine("3. Step Builder");
var stepGet = HttpRequestStepBuilder
    .Start()
    .ForUrl("https://api.example.com/users/42")
    .WithMethod("GET")
    .Build();

var stepPost = HttpRequestStepBuilder
    .Start()
    .ForUrl("https://api.example.com/users")
    .WithMethod("POST")
    .WithHeader("Authorization", "Bearer test-token")
    .WithHeader("Content-Type", "application/json")
    .WithBody("""{"name":"Ada"}""")
    .Build();

Print(stepGet);
Print(stepPost);

// CHANGE REQUEST HANDLING:
// The correlation ID and 30-second timeout become builder defaults. Callers do not need
// to repeat them, and the classic Director centralizes recurring request recipes. A single
// change to HttpRequestSnapshot.CreateDefaults or the builder base is enough.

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

    public static HttpRequestSnapshot CreateWithDefaults(
        string method,
        string url,
        Dictionary<string, string>? headers = null,
        string? body = null)
    {
        var requestHeaders = headers is null
            ? new Dictionary<string, string>()
            : new Dictionary<string, string>(headers);

        requestHeaders.TryAdd("Accept", "application/json");
        requestHeaders.TryAdd("X-Correlation-Id", Guid.NewGuid().ToString());

        return new HttpRequestSnapshot
        {
            Method = method,
            Url = url,
            Headers = requestHeaders,
            Body = body,
            TimeoutSeconds = 30
        };
    }
}

// --- Classic Builder with Director ---
// The builder holds construction state; the Director names reusable request recipes.
interface IHttpRequestBuilder
{
    IHttpRequestBuilder SetMethod(string method);
    IHttpRequestBuilder SetUrl(string url);
    IHttpRequestBuilder AddHeader(string name, string value);
    IHttpRequestBuilder SetBody(string body);
    HttpRequestSnapshot Build();
}

sealed class ClassicHttpRequestBuilder : IHttpRequestBuilder
{
    private string _method = "GET";
    private string _url = "";
    private readonly Dictionary<string, string> _headers = new();
    private string? _body;

    public IHttpRequestBuilder SetMethod(string method)
    {
        _method = method;
        return this;
    }

    public IHttpRequestBuilder SetUrl(string url)
    {
        _url = url;
        return this;
    }

    public IHttpRequestBuilder AddHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    public IHttpRequestBuilder SetBody(string body)
    {
        _body = body;
        return this;
    }

    public HttpRequestSnapshot Build() =>
        HttpRequestSnapshot.CreateWithDefaults(_method, _url, _headers, _body);
}

sealed class HttpRequestDirector
{
    private readonly IHttpRequestBuilder _builder;

    public HttpRequestDirector(IHttpRequestBuilder builder)
    {
        _builder = builder;
    }

    public HttpRequestSnapshot BuildGet(string url)
    {
        return _builder.SetMethod("GET").SetUrl(url).Build();
    }

    public HttpRequestSnapshot BuildAuthenticatedPost(
        string url,
        string authorization,
        string body)
    {
        return _builder
            .SetMethod("POST")
            .SetUrl(url)
            .AddHeader("Authorization", authorization)
            .AddHeader("Content-Type", "application/json")
            .SetBody(body)
            .Build();
    }
}

// --- Fluent Builder ---
// Method chaining keeps local construction readable without requiring a separate Director.
sealed class FluentHttpRequestBuilder
{
    private string _method = "GET";
    private string _url = "";
    private readonly Dictionary<string, string> _headers = new();
    private string? _body;

    public FluentHttpRequestBuilder ForUrl(string url)
    {
        _url = url;
        return this;
    }

    public FluentHttpRequestBuilder WithMethod(string method)
    {
        _method = method;
        return this;
    }

    public FluentHttpRequestBuilder WithHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    public FluentHttpRequestBuilder WithBody(string body)
    {
        _body = body;
        return this;
    }

    public HttpRequestSnapshot Build() =>
        HttpRequestSnapshot.CreateWithDefaults(_method, _url, _headers, _body);
}

// --- Step Builder ---
// Separate interfaces expose only valid next steps, preventing URL or method omission.
interface IHttpRequestUrlStep
{
    IHttpRequestMethodStep ForUrl(string url);
}

interface IHttpRequestMethodStep
{
    IHttpRequestBuildStep WithMethod(string method);
}

interface IHttpRequestBuildStep
{
    IHttpRequestBuildStep WithHeader(string name, string value);
    IHttpRequestBuildStep WithBody(string body);
    HttpRequestSnapshot Build();
}

sealed class HttpRequestStepBuilder :
    IHttpRequestUrlStep,
    IHttpRequestMethodStep,
    IHttpRequestBuildStep
{
    private string _url = "";
    private string _method = "GET";
    private readonly Dictionary<string, string> _headers = new();
    private string? _body;

    private HttpRequestStepBuilder()
    {
    }

    public static IHttpRequestUrlStep Start() => new HttpRequestStepBuilder();

    public IHttpRequestMethodStep ForUrl(string url)
    {
        _url = url;
        return this;
    }

    public IHttpRequestBuildStep WithMethod(string method)
    {
        _method = method;
        return this;
    }

    public IHttpRequestBuildStep WithHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    public IHttpRequestBuildStep WithBody(string body)
    {
        _body = body;
        return this;
    }

    public HttpRequestSnapshot Build() =>
        HttpRequestSnapshot.CreateWithDefaults(_method, _url, _headers, _body);
}
