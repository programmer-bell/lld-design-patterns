ILogger disabledLogger = NullLogger.Instance;
var disabledWorker = new Worker(disabledLogger);
disabledWorker.Work();

Console.WriteLine();
ILogger consoleLogger = new ConsoleLogger();
var consoleWorker = new Worker(consoleLogger);
consoleWorker.Work();

Console.WriteLine();
Console.WriteLine("C# nullable reference comparison");
ILogger? nullableLogger = null;
var nullableWorker = new NullableAwareWorker(nullableLogger);
nullableWorker.Work();

nullableLogger = new ConsoleLogger();
nullableWorker = new NullableAwareWorker(nullableLogger);
nullableWorker.Work();

// CHANGE REQUEST HANDLING:
// An absent logger is represented by NullLogger.Instance. Worker code always calls
// ILogger methods; there is no runtime null check. Nullable-aware code can also
// guard LoggerOrNull explicitly, but C# annotations themselves do not create a
// no-op logger or prevent every null value at runtime.

interface ILogger
{
    void Information(string message);
    void Error(string message);
}

sealed class ConsoleLogger : ILogger
{
    public void Information(string message)
    {
        Console.WriteLine($"INFO: {message}");
    }

    public void Error(string message)
    {
        Console.WriteLine($"ERROR: {message}");
    }
}

// --- Null Object ---
// The no-op implementation preserves ILogger so callers never branch on null.
sealed class NullLogger : ILogger
{
    public static NullLogger Instance { get; } = new();

    private NullLogger()
    {
    }

    public void Information(string message)
    {
    }

    public void Error(string message)
    {
    }
}

sealed class Worker
{
    private readonly ILogger _logger;

    public Worker(ILogger logger)
    {
        _logger = logger;
    }

    public void Work()
    {
        _logger.Information("Worker started");
        Console.WriteLine("Processing task");
        _logger.Information("Worker completed");
    }
}

// --- C# nullable reference types ---
// ILogger? expresses that absence is possible; guards are still required at runtime.
sealed class NullableAwareWorker
{
    private readonly ILogger? _logger;

    public NullableAwareWorker(ILogger? logger)
    {
        _logger = logger;
    }

    public void Work()
    {
        _logger?.Information("Worker started");
        Console.WriteLine("Processing task");
        _logger?.Information("Worker completed");
    }
}
