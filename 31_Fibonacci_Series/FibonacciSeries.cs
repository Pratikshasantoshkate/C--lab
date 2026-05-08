using System;
using System.Collections.Generic;

class FibonacciSeries
{
    // Recursive (simple but slow for large n)
    static long FibRecursive(int n)
    {
        if (n <= 1) return n;
        return FibRecursive(n - 1) + FibRecursive(n - 2);
    }

    // Iterative (efficient)
    static long FibIterative(int n)
    {
        if (n <= 1) return n;
        long a = 0, b = 1;
        for (int i = 2; i <= n; i++)
        {
            long temp = a + b;
            a = b;
            b = temp;
        }
        return b;
    }

    // Memoized recursive
    static Dictionary<int, long> memo = new Dictionary<int, long>();
    static long FibMemo(int n)
    {
        if (n <= 1) return n;
        if (memo.ContainsKey(n)) return memo[n];
        memo[n] = FibMemo(n - 1) + FibMemo(n - 2);
        return memo[n];
    }

    // Generator using yield
    static IEnumerable<long> FibSequence(int count)
    {
        long a = 0, b = 1;
        for (int i = 0; i < count; i++)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }

    static void Main()
    {
        Console.WriteLine("First 15 Fibonacci numbers (iterative):");
        for (int i = 0; i < 15; i++)
            Console.Write($"{FibIterative(i)} ");

        Console.WriteLine("\n\nUsing generator:");
        foreach (long fib in FibSequence(15))
            Console.Write($"{fib} ");

        Console.WriteLine("\n\nFib(10) recursive vs iterative vs memoized:");
        Console.WriteLine($"  Recursive:  {FibRecursive(10)}");
        Console.WriteLine($"  Iterative:  {FibIterative(10)}");
        Console.WriteLine($"  Memoized:   {FibMemo(10)}");

        Console.WriteLine("\nLarge Fibonacci numbers (memoized):");
        int[] indices = { 20, 30, 40, 50 };
        foreach (int i in indices)
            Console.WriteLine($"  Fib({i}) = {FibMemo(i)}");
    }
}
