Console.WriteLine("1. Classic observer");
var classicStock = new ClassicStock("MSFT", 420m);
classicStock.Attach(new ClassicDisplayObserver("Dashboard"));
classicStock.Attach(new ClassicEmailObserver("trader@example.com"));
classicStock.SetPrice(425m);

Console.WriteLine();
Console.WriteLine("2. C# event");
var eventStock = new EventStock("MSFT", 420m);
eventStock.PriceChanged += EventPriceChanged;
eventStock.SetPrice(430m);

Console.WriteLine();
Console.WriteLine("3. IObservable<T>");
var observableStock = new ObservableStock("MSFT", 420m);
using var displaySubscription = observableStock.Subscribe(new StockObserver(
    update => Console.WriteLine($"Reactive display: {update.Symbol} = {update.Price:C}")));
observableStock.SetPrice(435m);

static void EventPriceChanged(object? sender, StockPriceChangedEventArgs args)
{
    Console.WriteLine($"Event display: {args.Symbol} = {args.Price:C}");
}

sealed record StockPriceUpdate(string Symbol, decimal Price);

// --- Classic observer ---
interface IStockObserver
{
    void Update(StockPriceUpdate update);
}

sealed class ClassicStock
{
    private readonly List<IStockObserver> _observers = new();
    private StockPriceUpdate _update;

    public ClassicStock(string symbol, decimal price)
    {
        _update = new StockPriceUpdate(symbol, price);
    }

    public void Attach(IStockObserver observer) => _observers.Add(observer);

    public void SetPrice(decimal price)
    {
        _update = new StockPriceUpdate(_update.Symbol, price);
        foreach (var observer in _observers)
        {
            observer.Update(_update);
        }
    }
}

sealed class ClassicDisplayObserver : IStockObserver
{
    private readonly string _name;

    public ClassicDisplayObserver(string name) => _name = name;

    public void Update(StockPriceUpdate update)
    {
        Console.WriteLine($"Display {_name}: {update.Symbol} = {update.Price:C}");
    }
}

sealed class ClassicEmailObserver : IStockObserver
{
    private readonly string _address;

    public ClassicEmailObserver(string address) => _address = address;

    public void Update(StockPriceUpdate update)
    {
        Console.WriteLine($"Email {_address}: {update.Symbol} = {update.Price:C}");
    }
}

// --- C# event ---
sealed class StockPriceChangedEventArgs : EventArgs
{
    public StockPriceChangedEventArgs(string symbol, decimal price)
    {
        Symbol = symbol;
        Price = price;
    }

    public string Symbol { get; }
    public decimal Price { get; }
}

sealed class EventStock
{
    public event EventHandler<StockPriceChangedEventArgs>? PriceChanged;

    public EventStock(string symbol, decimal price)
    {
        Symbol = symbol;
        Price = price;
    }

    public string Symbol { get; }
    public decimal Price { get; private set; }

    public void SetPrice(decimal price)
    {
        Price = price;
        PriceChanged?.Invoke(this, new StockPriceChangedEventArgs(Symbol, Price));
    }
}

// --- IObservable<T> ---
sealed class ObservableStock : IObservable<StockPriceUpdate>
{
    private readonly List<IObserver<StockPriceUpdate>> _observers = new();
    private readonly string _symbol;
    private decimal _price;

    public ObservableStock(string symbol, decimal price)
    {
        _symbol = symbol;
        _price = price;
    }

    public IDisposable Subscribe(IObserver<StockPriceUpdate> observer)
    {
        _observers.Add(observer);
        return new Subscription(_observers, observer);
    }

    public void SetPrice(decimal price)
    {
        _price = price;
        var update = new StockPriceUpdate(_symbol, _price);
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(update);
        }
    }

    private sealed class Subscription : IDisposable
    {
        private readonly List<IObserver<StockPriceUpdate>> _observers;
        private IObserver<StockPriceUpdate>? _observer;

        public Subscription(
            List<IObserver<StockPriceUpdate>> observers,
            IObserver<StockPriceUpdate> observer)
        {
            _observers = observers;
            _observer = observer;
        }

        public void Dispose()
        {
            if (_observer is not null)
            {
                _observers.Remove(_observer);
                _observer = null;
            }
        }
    }
}

sealed class StockObserver : IObserver<StockPriceUpdate>
{
    private readonly Action<StockPriceUpdate> _onNext;

    public StockObserver(Action<StockPriceUpdate> onNext)
    {
        _onNext = onNext;
    }

    public void OnCompleted() { }
    public void OnError(Exception error) => Console.WriteLine(error.Message);
    public void OnNext(StockPriceUpdate value) => _onNext(value);
}
