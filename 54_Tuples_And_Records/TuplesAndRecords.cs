using System;
using System.Collections.Generic;
using System.Linq;

// Record type (C# 9+)
record Person(string FirstName, string LastName, int Age)
{
    public string FullName => $"{FirstName} {LastName}";
}

record Point(double X, double Y)
{
    public double DistanceTo(Point other) =>
        Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
}

class TuplesAndRecords
{
    // Method returning tuple
    static (double min, double max, double avg) GetStats(IEnumerable<double> values)
    {
        var list = values.ToList();
        return (list.Min(), list.Max(), list.Average());
    }

    // Method returning named tuple
    static (string winner, int score, string loser) GetMatchResult(string team1, int score1, string team2, int score2)
    {
        return score1 > score2
            ? (team1, score1, team2)
            : (team2, score2, team1);
    }

    static void Main()
    {
        // Basic tuples
        (string name, int age) person = ("Alice", 30);
        Console.WriteLine($"Name: {person.name}, Age: {person.age}");

        // Tuple deconstruction
        var (x, y, z) = (1.0, 2.0, 3.0);
        Console.WriteLine($"x={x}, y={y}, z={z}");

        // Tuple in methods
        double[] data = { 4.5, 2.1, 8.9, 3.3, 7.7 };
        var (min, max, avg) = GetStats(data);
        Console.WriteLine($"\nStats: Min={min}, Max={max}, Avg={avg:F2}");

        var result = GetMatchResult("Team A", 3, "Team B", 1);
        Console.WriteLine($"Winner: {result.winner} ({result.score}), Loser: {result.loser}");

        // Records
        Console.WriteLine("\nRecords:");
        Person p1 = new Person("John", "Doe", 28);
        Person p2 = new Person("Jane", "Doe", 25);
        Person p3 = p1 with { Age = 29 }; // Non-destructive mutation

        Console.WriteLine($"  {p1.FullName}, Age: {p1.Age}");
        Console.WriteLine($"  {p2.FullName}, Age: {p2.Age}");
        Console.WriteLine($"  p1 == p3: {p1 == p3}");
        Console.WriteLine($"  p1 with Age=29: {p3}");

        // Record Point
        Point pt1 = new Point(0, 0);
        Point pt2 = new Point(3, 4);
        Console.WriteLine($"\n  Distance from {pt1} to {pt2}: {pt1.DistanceTo(pt2):F2}");

        // List of tuples
        Console.WriteLine("\nLeaderboard:");
        var scores = new List<(string Name, int Score)>
        {
            ("Alice", 95), ("Bob", 87), ("Charlie", 92), ("Diana", 98)
        };
        scores.Sort((a, b) => b.Score.CompareTo(a.Score));
        for (int i = 0; i < scores.Count; i++)
            Console.WriteLine($"  {i + 1}. {scores[i].Name}: {scores[i].Score}");
    }
}
