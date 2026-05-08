using System;
using System.Collections.Generic;
using System.Linq;

class LambdaExpressions
{
    static void Main()
    {
        // Basic lambdas
        Func<int, int> square = x => x * x;
        Func<int, int, int> add = (a, b) => a + b;
        Func<string, bool> isLong = s => s.Length > 5;
        Action<string> print = s => Console.WriteLine($"  > {s}");

        Console.WriteLine($"Square(7) = {square(7)}");
        Console.WriteLine($"Add(3, 4) = {add(3, 4)}");
        Console.WriteLine($"IsLong(\"Hi\") = {isLong("Hi")}");
        Console.WriteLine($"IsLong(\"Hello World\") = {isLong("Hello World")}");

        // Lambdas with collections
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.WriteLine("\nEven numbers:");
        numbers.Where(n => n % 2 == 0).ToList().ForEach(n => Console.Write($"{n} "));

        Console.WriteLine("\nSquares of odd numbers:");
        numbers.Where(n => n % 2 != 0)
               .Select(n => n * n)
               .ToList()
               .ForEach(n => Console.Write($"{n} "));

        // Sorting with lambda
        List<string> words = new List<string> { "banana", "apple", "cherry", "date", "elderberry" };
        Console.WriteLine("\n\nWords sorted by length:");
        words.OrderBy(w => w.Length).ToList().ForEach(print);

        // Complex lambda
        var people = new[]
        {
            new { Name = "Alice", Age = 30 },
            new { Name = "Bob",   Age = 25 },
            new { Name = "Carol", Age = 35 }
        };

        Console.WriteLine("\nPeople over 28, sorted by name:");
        people.Where(p => p.Age > 28)
              .OrderBy(p => p.Name)
              .ToList()
              .ForEach(p => Console.WriteLine($"  {p.Name} ({p.Age})"));
    }
}
