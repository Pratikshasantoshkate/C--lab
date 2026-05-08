using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public double TotalValue => Price * Quantity;

    public override string ToString() =>
        $"[{Id:D3}] {Name,-20} | {Category,-12} | ${Price,8:F2} | Qty: {Quantity,4} | Value: ${TotalValue:F2}";
}

class Inventory
{
    private List<Product> products = new List<Product>();
    private int nextId = 1;

    public void AddProduct(string name, string category, double price, int qty)
    {
        products.Add(new Product
        {
            Id = nextId++,
            Name = name,
            Category = category,
            Price = price,
            Quantity = qty
        });
    }

    public bool UpdateStock(int id, int delta)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return false;
        if (product.Quantity + delta < 0) return false;
        product.Quantity += delta;
        return true;
    }

    public void PrintAll()
    {
        Console.WriteLine("\n--- Inventory ---");
        Console.WriteLine(new string('-', 75));
        foreach (var p in products.OrderBy(p => p.Category).ThenBy(p => p.Name))
            Console.WriteLine(p);
        Console.WriteLine(new string('-', 75));
        Console.WriteLine($"Total Products: {products.Count}");
        Console.WriteLine($"Total Value: ${products.Sum(p => p.TotalValue):F2}");
    }

    public void PrintLowStock(int threshold = 5)
    {
        var low = products.Where(p => p.Quantity <= threshold).ToList();
        Console.WriteLine($"\n--- Low Stock (≤{threshold}) ---");
        if (low.Count == 0) Console.WriteLine("No low stock items.");
        else low.ForEach(p => Console.WriteLine(p));
    }

    public void PrintByCategory()
    {
        Console.WriteLine("\n--- By Category ---");
        var grouped = products.GroupBy(p => p.Category);
        foreach (var group in grouped)
        {
            Console.WriteLine($"\n{group.Key}:");
            foreach (var p in group)
                Console.WriteLine($"  {p.Name}: ${p.Price:F2} x {p.Quantity}");
        }
    }
}

class InventorySystem
{
    static void Main()
    {
        Inventory inv = new Inventory();

        inv.AddProduct("Laptop",       "Electronics", 999.99, 15);
        inv.AddProduct("Mouse",        "Electronics",  29.99, 50);
        inv.AddProduct("Keyboard",     "Electronics",  79.99, 30);
        inv.AddProduct("Desk Chair",   "Furniture",   299.99,  8);
        inv.AddProduct("Standing Desk","Furniture",   499.99,  3);
        inv.AddProduct("Notebook",     "Stationery",    4.99, 200);
        inv.AddProduct("Pen Set",      "Stationery",    9.99,  4);
        inv.AddProduct("Monitor",      "Electronics", 349.99, 12);

        inv.PrintAll();
        inv.PrintLowStock();
        inv.PrintByCategory();

        // Update stock
        Console.WriteLine("\n--- Stock Updates ---");
        inv.UpdateStock(1, -3);  // Sold 3 laptops
        inv.UpdateStock(6, 100); // Restocked notebooks
        Console.WriteLine("Updated stock for Laptop (-3) and Notebook (+100)");
        inv.PrintLowStock();
    }
}
