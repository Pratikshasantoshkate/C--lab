using System;

// State interface
interface IOrderState
{
    void Process(Order order);
    void Cancel(Order order);
    string StateName { get; }
}

// Context
class Order
{
    public int Id { get; }
    public string Product { get; }
    public double Amount { get; }
    public IOrderState State { get; set; }

    public Order(int id, string product, double amount)
    {
        Id = id;
        Product = product;
        Amount = amount;
        State = new PendingState();
    }

    public void Process() => State.Process(this);
    public void Cancel() => State.Cancel(this);

    public void PrintStatus()
        => Console.WriteLine($"  Order #{Id} ({Product}, ${Amount:F2}): [{State.StateName}]");
}

// Concrete states
class PendingState : IOrderState
{
    public string StateName => "PENDING";

    public void Process(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Payment confirmed. Moving to PROCESSING.");
        order.State = new ProcessingState();
    }

    public void Cancel(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Cancelled before processing.");
        order.State = new CancelledState();
    }
}

class ProcessingState : IOrderState
{
    public string StateName => "PROCESSING";

    public void Process(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Packed and ready. Moving to SHIPPED.");
        order.State = new ShippedState();
    }

    public void Cancel(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Cancellation requested. Refund initiated.");
        order.State = new CancelledState();
    }
}

class ShippedState : IOrderState
{
    public string StateName => "SHIPPED";

    public void Process(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Delivered! Moving to DELIVERED.");
        order.State = new DeliveredState();
    }

    public void Cancel(Order order)
    {
        Console.WriteLine($"  Order #{order.Id}: Cannot cancel - already shipped!");
    }
}

class DeliveredState : IOrderState
{
    public string StateName => "DELIVERED";

    public void Process(Order order)
        => Console.WriteLine($"  Order #{order.Id}: Already delivered.");

    public void Cancel(Order order)
        => Console.WriteLine($"  Order #{order.Id}: Cannot cancel - already delivered!");
}

class CancelledState : IOrderState
{
    public string StateName => "CANCELLED";

    public void Process(Order order)
        => Console.WriteLine($"  Order #{order.Id}: Cannot process - order is cancelled.");

    public void Cancel(Order order)
        => Console.WriteLine($"  Order #{order.Id}: Already cancelled.");
}

class StatePattern
{
    static void Main()
    {
        Console.WriteLine("=== Order State Machine ===\n");

        // Normal flow
        Order order1 = new Order(1001, "Laptop", 999.99);
        order1.PrintStatus();
        order1.Process(); order1.PrintStatus();
        order1.Process(); order1.PrintStatus();
        order1.Process(); order1.PrintStatus();
        order1.Cancel();  // Too late

        Console.WriteLine();

        // Cancelled early
        Order order2 = new Order(1002, "Phone", 599.99);
        order2.PrintStatus();
        order2.Process(); order2.PrintStatus();
        order2.Cancel();  order2.PrintStatus();
        order2.Process(); // Should fail

        Console.WriteLine();

        // Cancel in pending
        Order order3 = new Order(1003, "Tablet", 399.99);
        order3.PrintStatus();
        order3.Cancel(); order3.PrintStatus();
    }
}
