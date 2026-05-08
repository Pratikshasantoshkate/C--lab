using System;
using System.Collections.Generic;

// Custom event args
class OrderEventArgs : EventArgs
{
    public int OrderId { get; }
    public string Product { get; }
    public double Amount { get; }
    public DateTime Timestamp { get; }

    public OrderEventArgs(int id, string product, double amount)
    {
        OrderId = id;
        Product = product;
        Amount = amount;
        Timestamp = DateTime.Now;
    }
}

class StockEventArgs : EventArgs
{
    public string ProductName { get; }
    public int RemainingStock { get; }
    public StockEventArgs(string name, int stock) { ProductName = name; RemainingStock = stock; }
}

// Event publisher
class OrderProcessor
{
    // Events
    public event EventHandler<OrderEventArgs> OrderPlaced;
    public event EventHandler<OrderEventArgs> OrderShipped;
    public event EventHandler<OrderEventArgs> OrderCancelled;
    public event EventHandler<StockEventArgs> LowStockAlert;

    private Dictionary<string, int> inventory = new Dictionary<string, int>
    {
        { "Laptop", 10 }, { "Phone", 5 }, { "Tablet", 2 }
    };

    private int nextOrderId = 1001;

    public bool PlaceOrder(string product, double amount)
    {
        if (!inventory.ContainsKey(product) || inventory[product] == 0)
        {
            Console.WriteLine($"  [OrderProcessor] '{product}' out of stock!");
            return false;
        }

        inventory[product]--;
        var args = new OrderEventArgs(nextOrderId++, product, amount);
        Console.WriteLine($"  [OrderProcessor] Order #{args.OrderId} placed for {product}");

        OrderPlaced?.Invoke(this, args);

        if (inventory[product] <= 2)
            LowStockAlert?.Invoke(this, new StockEventArgs(product, inventory[product]));

        return true;
    }

    public void ShipOrder(int orderId, string product, double amount)
    {
        var args = new OrderEventArgs(orderId, product, amount);
        Console.WriteLine($"  [OrderProcessor] Order #{orderId} shipped");
        OrderShipped?.Invoke(this, args);
    }

    public void CancelOrder(int orderId, string product, double amount)
    {
        var args = new OrderEventArgs(orderId, product, amount);
        Console.WriteLine($"  [OrderProcessor] Order #{orderId} cancelled");
        OrderCancelled?.Invoke(this, args);
    }
}

// Event subscribers
class EmailNotifier
{
    public void OnOrderPlaced(object sender, OrderEventArgs e)
        => Console.WriteLine($"  [Email] Confirmation sent for Order #{e.OrderId}: {e.Product} (${e.Amount:F2})");

    public void OnOrderShipped(object sender, OrderEventArgs e)
        => Console.WriteLine($"  [Email] Shipping notification for Order #{e.OrderId}");

    public void OnOrderCancelled(object sender, OrderEventArgs e)
        => Console.WriteLine($"  [Email] Cancellation confirmed for Order #{e.OrderId}");
}

class InventoryManager
{
    public void OnLowStock(object sender, StockEventArgs e)
        => Console.WriteLine($"  [Inventory] WARNING: '{e.ProductName}' low stock! Only {e.RemainingStock} left. Reorder needed.");

    public void OnOrderPlaced(object sender, OrderEventArgs e)
        => Console.WriteLine($"  [Inventory] Stock decremented for {e.Product}");
}

class AnalyticsService
{
    private double totalRevenue = 0;
    private int totalOrders = 0;

    public void OnOrderPlaced(object sender, OrderEventArgs e)
    {
        totalRevenue += e.Amount;
        totalOrders++;
        Console.WriteLine($"  [Analytics] Order tracked. Total orders: {totalOrders}, Revenue: ${totalRevenue:F2}");
    }
}

class EventSystem
{
    static void Main()
    {
        Console.WriteLine("=== Event-Driven Order System ===\n");

        OrderProcessor processor = new OrderProcessor();
        EmailNotifier emailer = new EmailNotifier();
        InventoryManager inventory = new InventoryManager();
        AnalyticsService analytics = new AnalyticsService();

        // Subscribe to events
        processor.OrderPlaced    += emailer.OnOrderPlaced;
        processor.OrderPlaced    += inventory.OnOrderPlaced;
        processor.OrderPlaced    += analytics.OnOrderPlaced;
        processor.OrderShipped   += emailer.OnOrderShipped;
        processor.OrderCancelled += emailer.OnOrderCancelled;
        processor.LowStockAlert  += inventory.OnLowStock;

        Console.WriteLine("--- Placing Orders ---");
        processor.PlaceOrder("Laptop", 999.99);
        Console.WriteLine();
        processor.PlaceOrder("Tablet", 399.99);
        Console.WriteLine();
        processor.PlaceOrder("Tablet", 399.99); // Low stock trigger
        Console.WriteLine();
        processor.PlaceOrder("Tablet", 399.99); // Out of stock

        Console.WriteLine("\n--- Shipping & Cancelling ---");
        processor.ShipOrder(1001, "Laptop", 999.99);
        Console.WriteLine();
        processor.CancelOrder(1002, "Tablet", 399.99);
    }
}
