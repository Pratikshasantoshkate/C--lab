using System;
using System.Collections.Generic;
using System.Linq;

static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        s = s.ToLower();
        return s == new string(s.Reverse().ToArray());
    }

    public static string Truncate(this string s, int maxLength, string suffix = "...")
    {
        if (s.Length <= maxLength) return s;
        return s[..(maxLength - suffix.Length)] + suffix;
    }

    public static string ToTitleCase(this string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        return string.Join(" ", s.Split(' ').Select(w =>
            w.Length > 0 ? char.ToUpper(w[0]) + w[1..].ToLower() : w));
    }

    public static int WordCount(this string s) =>
        s.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;

    public static bool IsNumeric(this string s) => double.TryParse(s, out _);
}

static class IntExtensions
{
    public static bool IsPrime(this int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }

    public static int Factorial(this int n) => n <= 1 ? 1 : n * (n - 1).Factorial();

    public static IEnumerable<int> To(this int start, int end)
    {
        for (int i = start; i <= end; i++) yield return i;
    }
}

static class ListExtensions
{
    public static void Shuffle<T>(this List<T> list)
    {
        Random rng = new Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public static List<List<T>> Chunk<T>(this List<T> list, int size)
    {
        var chunks = new List<List<T>>();
        for (int i = 0; i < list.Count; i += size)
            chunks.Add(list.GetRange(i, Math.Min(size, list.Count - i)));
        return chunks;
    }
}

class ExtensionMethods
{
    static void Main()
    {
        // String extensions
        Console.WriteLine("String Extensions:");
        Console.WriteLine($"  'racecar'.IsPalindrome() = {"racecar".IsPalindrome()}");
        Console.WriteLine($"  'hello'.IsPalindrome()   = {"hello".IsPalindrome()}");
        Console.WriteLine($"  Truncate: '{"Hello, World!"}'.Truncate(8) = '{"Hello, World!".Truncate(8)}'");
        Console.WriteLine($"  TitleCase: '{"hello world"}'.ToTitleCase() = '{"hello world".ToTitleCase()}'");
        Console.WriteLine($"  WordCount: '{"one two three"}'.WordCount() = {"one two three".WordCount()}");
        Console.WriteLine($"  '42'.IsNumeric() = {"42".IsNumeric()}");
        Console.WriteLine($"  'abc'.IsNumeric() = {"abc".IsNumeric()}");

        // Int extensions
        Console.WriteLine("\nInt Extensions:");
        Console.WriteLine($"  7.IsPrime() = {7.IsPrime()}");
        Console.WriteLine($"  10.IsPrime() = {10.IsPrime()}");
        Console.WriteLine($"  5.Factorial() = {5.Factorial()}");
        Console.Write("  1.To(10): ");
        foreach (int n in 1.To(10)) Console.Write($"{n} ");

        // List extensions
        Console.WriteLine("\n\nList Extensions:");
        List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var chunks = nums.Chunk(3);
        Console.WriteLine("  Chunks of 3:");
        chunks.ForEach(c => Console.WriteLine($"    [{string.Join(", ", c)}]"));

        nums.Shuffle();
        Console.WriteLine($"  Shuffled: [{string.Join(", ", nums)}]");
    }
}
