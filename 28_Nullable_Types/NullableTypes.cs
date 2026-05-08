using System;

class NullableTypes
{
    static int? FindIndex(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == target) return i;
        return null;
    }

    static double? SafeDivide(double a, double b)
        => b == 0 ? null : a / b;

    static void Main()
    {
        // Nullable value types
        int? age = null;
        Console.WriteLine($"age is null: {age == null}");
        Console.WriteLine($"age HasValue: {age.HasValue}");

        age = 25;
        Console.WriteLine($"age HasValue: {age.HasValue}");
        Console.WriteLine($"age Value: {age.Value}");

        // Null coalescing operator (??)
        int result = age ?? 0;
        Console.WriteLine($"age ?? 0 = {result}");

        int? nullAge = null;
        Console.WriteLine($"nullAge ?? 18 = {nullAge ?? 18}");

        // Null conditional operator (?.)
        string name = null;
        Console.WriteLine($"name?.Length = {name?.Length}");
        name = "Alice";
        Console.WriteLine($"name?.Length = {name?.Length}");

        // Null coalescing assignment (??=)
        string greeting = null;
        greeting ??= "Hello, World!";
        Console.WriteLine($"greeting = {greeting}");

        // Nullable in methods
        int[] numbers = { 10, 20, 30, 40, 50 };
        int? idx = FindIndex(numbers, 30);
        Console.WriteLine($"\nIndex of 30: {idx ?? -1}");
        idx = FindIndex(numbers, 99);
        Console.WriteLine($"Index of 99: {idx?.ToString() ?? "Not found"}");

        // Safe divide
        double? div1 = SafeDivide(10, 3);
        double? div2 = SafeDivide(10, 0);
        Console.WriteLine($"\n10 / 3 = {div1:F4}");
        Console.WriteLine($"10 / 0 = {div2?.ToString() ?? "Undefined"}");
    }
}
