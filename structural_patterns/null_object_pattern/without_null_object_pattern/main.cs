var service = new Worker(null);
service.Work();

service = new Worker(new ConsoleLogger());
service.Work();

// CHANGE REQUEST:
// Remove repeated null checks by always supplying an ILogger implementation.
// The worker currently has to decide whether its logger exists before every
// logging operation. Adding more log calls increases the chance a call is added
// in one path but accidentally omitted from the null guard.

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

sealed class Worker
{
    private readonly ILogger? _logger;

    public Worker(ILogger? logger)
    {
        _logger = logger;
    }

    public void Work()
    {
        if (_logger is not null)
        {
            _logger.Information("Worker started");
        }

        Console.WriteLine("Processing task");

        if (_logger is not null)
        {
            _logger.Information("Worker completed");
        }
    }
}
