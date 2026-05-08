using System;
using System.Collections.Generic;
using System.Collections.Immutable;

// Immutable class (manual)
sealed class ImmutablePoint
{
    public double X { get; }
    public double Y { get; }

    public ImmutablePoint(double x, double y) { X = x; Y = y; }

    public ImmutablePoint WithX(double x) => new ImmutablePoint(x, Y);
    public ImmutablePoint WithY(double y) => new ImmutablePoint(X, y);
    public ImmutablePoint Translate(double dx, double dy) => new ImmutablePoint(X + dx, Y + dy);
    public double DistanceTo(ImmutablePoint other) =>
        Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));

    public override string ToString() => $"({X}, {Y})";
    public override bool Equals(object obj) => obj is ImmutablePoint p && X == p.X && Y == p.Y;
    public override int GetHashCode() => HashCode.Combine(X, Y);
}

// Immutable record (C# 9+)
record ImmutablePerson(string Name, int Age, string Email)
{
    public ImmutablePerson Birthday() => this with { Age = Age + 1 };
    public ImmutablePerson ChangeEmail(string email) => this with { Email = email };
}

class ImmutableTypes
{
    static void Main()
    {
        // Immutable point
        Console.WriteLine("=== Immutable Point ===");
        ImmutablePoint p1 = new ImmutablePoint(3, 4);
        ImmutablePoint p2 = p1.Translate(1, 1);
        ImmutablePoint p3 = p1.WithX(10);

        Console.WriteLine($"p1 = {p1}");
        Console.WriteLine($"p2 = p1.Translate(1,1) = {p2}");
        Console.WriteLine($"p3 = p1.WithX(10) = {p3}");
        Console.WriteLine($"p1 unchanged: {p1}");
        Console.WriteLine($"Distance p1 to p2: {p1.DistanceTo(p2):F2}");

        // Immutable record
        Console.WriteLine("\n=== Immutable Record ===");
        ImmutablePerson person = new ImmutablePerson("Alice", 30, "alice@old.com");
        ImmutablePerson older = person.Birthday();
        ImmutablePerson updated = person.ChangeEmail("alice@new.com");

        Console.WriteLine($"Original: {person}");
        Console.WriteLine($"Birthday: {older}");
        Console.WriteLine($"Updated:  {updated}");
        Console.WriteLine($"Original unchanged: {person}");
        Console.WriteLine($"person == older: {person == older}");

        // Immutable collections
        Console.WriteLine("\n=== Immutable Collections ===");
        ImmutableList<int> list1 = ImmutableList.Create(1, 2, 3, 4, 5);
        ImmutableList<int> list2 = list1.Add(6);
        ImmutableList<int> list3 = list1.Remove(3);

        Console.WriteLine($"list1: [{string.Join(", ", list1)}]");
        Console.WriteLine($"list2 (add 6): [{string.Join(", ", list2)}]");
        Console.WriteLine($"list3 (remove 3): [{string.Join(", ", list3)}]");
        Console.WriteLine($"list1 unchanged: [{string.Join(", ", list1)}]");

        ImmutableDictionary<string, int> dict1 = ImmutableDictionary.Create<string, int>()
            .Add("a", 1).Add("b", 2).Add("c", 3);
        ImmutableDictionary<string, int> dict2 = dict1.SetItem("b", 99).Add("d", 4);

        Console.WriteLine($"\ndict1: {string.Join(", ", dict1.Select(kv => $"{kv.Key}={kv.Value}"))}");
        Console.WriteLine($"dict2: {string.Join(", ", dict2.Select(kv => $"{kv.Key}={kv.Value}"))}");
    }
}
