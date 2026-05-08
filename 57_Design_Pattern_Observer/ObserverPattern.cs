using System;
using System.Collections.Generic;

// Observer interface
interface IObserver<T>
{
    void Update(T data);
    string Name { get; }
}

// Subject interface
interface ISubject<T>
{
    void Subscribe(IObserver<T> observer);
    void Unsubscribe(IObserver<T> observer);
    void Notify(T data);
}

// Stock price subject
class StockMarket : ISubject<(string symbol, double price)>
{
    private List<IObserver<(string, double)>> observers = new List<IObserver<(string, double)>>();
    private Dictionary<string, double> prices = new Dictionary<string, double>();

    public void Subscribe(IObserver<(string, double)> observer)
    {
        observers.Add(observer);
        Console.WriteLine($"  {observer.Name} subscribed.");
    }

    public void Unsubscribe(IObserver<(string, double)> observer)
    {
        observers.Remove(observer);
        Console.WriteLine($"  {observer.Name} unsubscribed.");
    }

    public void Notify((string, double) data) =>
        observers.ForEach(o => o.Update(data));

    public void UpdatePrice(string symbol, double newPrice)
    {
        double oldPrice = prices.GetValueOrDefault(symbol, newPrice);
        prices[symbol] = newPrice;
        double change = newPrice - oldPrice;
        Console.WriteLine($"\n[Market] {symbol}: ${newPrice:F2} ({(change >= 0 ? "+" : "")}{change:F2})");
        Notify((symbol, newPrice));
    }
}

// Concrete observers
class StockAlert : IObserver<(string symbol, double price)>
{
    public string Name { get; }
    private double threshold;

    public StockAlert(string name, double threshold)
    {
        Name = name;
        this.threshold = threshold;
    }

    public void Update((string symbol, double price) data)
    {
        if (data.price >= threshold)
            Console.WriteLine($"  [{Name}] ALERT: {data.symbol} reached ${data.price:F2} (threshold: ${threshold})");
    }
}

class StockLogger : IObserver<(string symbol, double price)>
{
    public string Name => "Logger";
    private List<string> log = new List<string>();

    public void Update((string symbol, double price) data)
    {
        string entry = $"{DateTime.Now:HH:mm:ss} - {data.symbol}: ${data.price:F2}";
        log.Add(entry);
        Console.WriteLine($"  [Logger] Recorded: {entry}");
    }

    public void PrintLog()
    {
        Console.WriteLine("\n--- Price Log ---");
        log.ForEach(e => Console.WriteLine($"  {e}"));
    }
}

class ObserverPattern
{
    static void Main()
    {
        StockMarket market = new StockMarket();
        StockLogger logger = new StockLogger();
        StockAlert alert1 = new StockAlert("Alert-High", 155);
        StockAlert alert2 = new StockAlert("Alert-VeryHigh", 160);

        Console.WriteLine("Subscribing observers:");
        market.Subscribe(logger);
        market.Subscribe(alert1);
        market.Subscribe(alert2);

        market.UpdatePrice("AAPL", 150.00);
        market.UpdatePrice("AAPL", 153.50);
        market.UpdatePrice("AAPL", 157.20);

        Console.WriteLine("\nUnsubscribing Alert-High:");
        market.Unsubscribe(alert1);

        market.UpdatePrice("AAPL", 162.00);

        logger.PrintLog();
    }
}
