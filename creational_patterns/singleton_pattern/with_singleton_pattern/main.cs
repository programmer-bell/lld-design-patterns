Console.WriteLine("Singleton app configuration - concurrent access");

Demonstrate("Eager", () => EagerAppConfiguration.Instance, () => EagerAppConfiguration.LoadCount);
Demonstrate("Lock", () => LockAppConfiguration.Instance, () => LockAppConfiguration.LoadCount);
Demonstrate("Double-checked lock", () => DoubleCheckedAppConfiguration.Instance, () => DoubleCheckedAppConfiguration.LoadCount);
Demonstrate("Lazy<T>", () => LazyAppConfiguration.Instance, () => LazyAppConfiguration.LoadCount);
Demonstrate("Static nested holder", () => NestedHolderAppConfiguration.Instance, () => NestedHolderAppConfiguration.LoadCount);

static void Demonstrate(string name, Func<IAppConfiguration> getInstance, Func<int> getLoadCount)
{
    IAppConfiguration? first = null;
    var allSameInstance = true;

    // Real concurrent calls exercise the instance property during initialization.
    Parallel.For(0, 32, index =>
    {
        var instance = getInstance();

        lock (typeof(object))
        {
            first ??= instance;
            allSameInstance &= ReferenceEquals(first, instance);
        }
    });

    var configuration = getInstance();
    Console.WriteLine($"{name}: {configuration.Environment}, {configuration.ApiTimeoutSeconds}s");
    Console.WriteLine($"  same instance: {allSameInstance}, load count: {getLoadCount()}");
}

interface IAppConfiguration
{
    string Environment { get; }
    int ApiTimeoutSeconds { get; }
}

abstract class AppConfigurationBase : IAppConfiguration
{
    protected AppConfigurationBase()
    {
        Environment = "Production";
        ApiTimeoutSeconds = 30;
    }

    public string Environment { get; }
    public int ApiTimeoutSeconds { get; }
}

// --- Eager initialization ---
// The CLR creates the instance when the type is first used. It is simple and thread-safe,
// but it cannot delay initialization until Instance is requested.
sealed class EagerAppConfiguration : AppConfigurationBase
{
    private static readonly EagerAppConfiguration _instance = new();
    private static int _loadCount;

    private EagerAppConfiguration()
    {
        Interlocked.Increment(ref _loadCount);
    }

    public static EagerAppConfiguration Instance => _instance;
    public static int LoadCount => Volatile.Read(ref _loadCount);
}

// --- Lock ---
// Every access takes the lock. This is easy to verify but serializes even completed reads.
sealed class LockAppConfiguration : AppConfigurationBase
{
    private static readonly object _gate = new();
    private static LockAppConfiguration? _instance;
    private static int _loadCount;

    private LockAppConfiguration()
    {
        Interlocked.Increment(ref _loadCount);
    }

    public static LockAppConfiguration Instance
    {
        get
        {
            lock (_gate)
            {
                _instance ??= new LockAppConfiguration();
                return _instance;
            }
        }
    }

    public static int LoadCount => Volatile.Read(ref _loadCount);
}

// --- Double-checked lock ---
// An unlocked fast path avoids repeated locking, while the second check prevents duplicate
// construction among threads that pass the fast path together.
sealed class DoubleCheckedAppConfiguration : AppConfigurationBase
{
    private static readonly object _gate = new();
    private static DoubleCheckedAppConfiguration? _instance;
    private static int _loadCount;

    private DoubleCheckedAppConfiguration()
    {
        Interlocked.Increment(ref _loadCount);
    }

    public static DoubleCheckedAppConfiguration Instance
    {
        get
        {
            var observed = Volatile.Read(ref _instance);
            if (observed is not null)
            {
                return observed;
            }

            lock (_gate)
            {
                if (_instance is null)
                {
                    Interlocked.Exchange(ref _instance, new DoubleCheckedAppConfiguration());
                }

                return _instance;
            }
        }
    }

    public static int LoadCount => Volatile.Read(ref _loadCount);
}

// --- Lazy<T> ---
// Lazy<T> owns publication and threading semantics, making the implementation concise.
sealed class LazyAppConfiguration : AppConfigurationBase
{
    private static readonly Lazy<LazyAppConfiguration> _instance =
        new(() => new LazyAppConfiguration(), LazyThreadSafetyMode.ExecutionAndPublication);
    private static int _loadCount;

    private LazyAppConfiguration()
    {
        Interlocked.Increment(ref _loadCount);
    }

    public static LazyAppConfiguration Instance => _instance.Value;
    public static int LoadCount => Volatile.Read(ref _loadCount);
}

// --- Static nested holder ---
// The holder is initialized only when Instance is first accessed. The CLR guarantees
// safe publication, without lock code in the public property.
sealed class NestedHolderAppConfiguration : AppConfigurationBase
{
    private static int _loadCount;

    private NestedHolderAppConfiguration()
    {
        Interlocked.Increment(ref _loadCount);
    }

    public static NestedHolderAppConfiguration Instance => Holder.Instance;
    public static int LoadCount => Volatile.Read(ref _loadCount);

    private static class Holder
    {
        internal static readonly NestedHolderAppConfiguration Instance =
            new NestedHolderAppConfiguration();
    }
}
