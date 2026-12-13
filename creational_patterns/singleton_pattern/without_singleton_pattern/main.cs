Console.WriteLine("App configuration - separate instances");

var primary = AppConfiguration.Load();
var worker = AppConfiguration.Load();

Console.WriteLine($"primary: {primary.Environment}, {primary.ApiTimeoutSeconds}s");
Console.WriteLine($"worker:  {worker.Environment}, {worker.ApiTimeoutSeconds}s");
Console.WriteLine($"same instance: {ReferenceEquals(primary, worker)}");
Console.WriteLine($"load count: {AppConfiguration.LoadCount}");

// CHANGE REQUEST:
// Configuration must be loaded once and shared by every component. This requires
// AppConfiguration.Load to cache an instance and guarantee one initialization across
// concurrent callers. The current program has no shared cache, and making one would
// require changing every component that calls Load, as well as adding locking or
// synchronization that can be omitted or implemented inconsistently.
sealed class AppConfiguration
{
    private static int _loadCount;

    private AppConfiguration(string environment, int apiTimeoutSeconds)
    {
        Environment = environment;
        ApiTimeoutSeconds = apiTimeoutSeconds;
        Interlocked.Increment(ref _loadCount);
    }

    public string Environment { get; }
    public int ApiTimeoutSeconds { get; }
    public static int LoadCount => Volatile.Read(ref _loadCount);

    public static AppConfiguration Load()
    {
        return new AppConfiguration(
            environment: "Production",
            apiTimeoutSeconds: 30);
    }
}
