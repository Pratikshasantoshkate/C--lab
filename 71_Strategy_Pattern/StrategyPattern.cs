using System;
using System.Collections.Generic;
using System.Linq;

// Sorting strategy
interface ISortStrategy<T>
{
    void Sort(List<T> data);
    string Name { get; }
}

class BubbleSortStrategy<T> : ISortStrategy<T> where T : IComparable<T>
{
    public string Name => "Bubble Sort";
    public void Sort(List<T> data)
    {
        for (int i = 0; i < data.Count - 1; i++)
            for (int j = 0; j < data.Count - i - 1; j++)
                if (data[j].CompareTo(data[j + 1]) > 0)
                    (data[j], data[j + 1]) = (data[j + 1], data[j]);
    }
}

class LinqSortStrategy<T> : ISortStrategy<T> where T : IComparable<T>
{
    public string Name => "LINQ Sort";
    public void Sort(List<T> data)
    {
        var sorted = data.OrderBy(x => x).ToList();
        data.Clear();
        data.AddRange(sorted);
    }
}

class Sorter<T> where T : IComparable<T>
{
    private ISortStrategy<T> strategy;

    public Sorter(ISortStrategy<T> strategy) => this.strategy = strategy;
    public void SetStrategy(ISortStrategy<T> strategy) => this.strategy = strategy;

    public void Sort(List<T> data)
    {
        Console.WriteLine($"Using: {strategy.Name}");
        strategy.Sort(data);
    }
}

// Payment strategy
interface IPaymentStrategy
{
    bool Pay(double amount);
    string MethodName { get; }
}

class CreditCardPayment : IPaymentStrategy
{
    private string cardNumber;
    private double limit;
    private double balance;

    public string MethodName => "Credit Card";

    public CreditCardPayment(string cardNumber, double limit)
    {
        this.cardNumber = cardNumber;
        this.limit = limit;
        balance = 0;
    }

    public bool Pay(double amount)
    {
        if (balance + amount > limit)
        {
            Console.WriteLine($"  Credit limit exceeded! (limit: ${limit}, used: ${balance})");
            return false;
        }
        balance += amount;
        Console.WriteLine($"  Charged ${amount:F2} to card ending {cardNumber[^4..]}. Balance: ${balance:F2}");
        return true;
    }
}

class PayPalPayment : IPaymentStrategy
{
    private string email;
    private double walletBalance;

    public string MethodName => "PayPal";

    public PayPalPayment(string email, double balance)
    {
        this.email = email;
        walletBalance = balance;
    }

    public bool Pay(double amount)
    {
        if (amount > walletBalance)
        {
            Console.WriteLine($"  Insufficient PayPal balance! (have: ${walletBalance})");
            return false;
        }
        walletBalance -= amount;
        Console.WriteLine($"  Paid ${amount:F2} via PayPal ({email}). Remaining: ${walletBalance:F2}");
        return true;
    }
}

class ShoppingCart
{
    private IPaymentStrategy paymentStrategy;
    private List<(string item, double price)> items = new List<(string, double)>();

    public void SetPaymentMethod(IPaymentStrategy strategy) => paymentStrategy = strategy;
    public void AddItem(string item, double price) => items.Add((item, price));

    public void Checkout()
    {
        double total = items.Sum(i => i.price);
        Console.WriteLine($"\nCheckout ({paymentStrategy.MethodName}):");
        items.ForEach(i => Console.WriteLine($"  {i.item}: ${i.price:F2}"));
        Console.WriteLine($"  Total: ${total:F2}");
        bool success = paymentStrategy.Pay(total);
        Console.WriteLine(success ? "  Payment successful!" : "  Payment failed!");
    }
}

class StrategyPattern
{
    static void Main()
    {
        // Sorting strategy
        Console.WriteLine("=== Sorting Strategy ===");
        List<int> nums = new List<int> { 5, 2, 8, 1, 9, 3 };
        Sorter<int> sorter = new Sorter<int>(new BubbleSortStrategy<int>());
        sorter.Sort(nums);
        Console.WriteLine($"Result: [{string.Join(", ", nums)}]");

        nums = new List<int> { 5, 2, 8, 1, 9, 3 };
        sorter.SetStrategy(new LinqSortStrategy<int>());
        sorter.Sort(nums);
        Console.WriteLine($"Result: [{string.Join(", ", nums)}]");

        // Payment strategy
        Console.WriteLine("\n=== Payment Strategy ===");
        ShoppingCart cart = new ShoppingCart();
        cart.AddItem("Laptop", 999.99);
        cart.AddItem("Mouse", 29.99);
        cart.AddItem("Keyboard", 79.99);

        cart.SetPaymentMethod(new CreditCardPayment("4532015112830366", 2000));
        cart.Checkout();

        cart.SetPaymentMethod(new PayPalPayment("user@example.com", 500));
        cart.Checkout();
    }
}
