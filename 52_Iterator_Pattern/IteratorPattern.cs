using System;
using System.Collections;
using System.Collections.Generic;

// Custom collection with iterator
class NumberRange : IEnumerable<int>
{
    private int start, end, step;

    public NumberRange(int start, int end, int step = 1)
    {
        this.start = start;
        this.end = end;
        this.step = step;
    }

    public IEnumerator<int> GetEnumerator()
    {
        for (int i = start; i <= end; i += step)
            yield return i;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// Infinite sequence generator
class InfiniteSequence
{
    public static IEnumerable<long> Fibonacci()
    {
        long a = 0, b = 1;
        while (true)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }

    public static IEnumerable<int> Primes()
    {
        yield return 2;
        List<int> found = new List<int> { 2 };
        int candidate = 3;
        while (true)
        {
            bool isPrime = true;
            foreach (int p in found)
            {
                if (p * p > candidate) break;
                if (candidate % p == 0) { isPrime = false; break; }
            }
            if (isPrime) { found.Add(candidate); yield return candidate; }
            candidate += 2;
        }
    }
}

// Tree iterator
class BinaryTree
{
    public int Value;
    public BinaryTree Left, Right;

    public BinaryTree(int value) { Value = value; }

    public IEnumerable<int> InOrder()
    {
        if (Left != null)
            foreach (int v in Left.InOrder()) yield return v;
        yield return Value;
        if (Right != null)
            foreach (int v in Right.InOrder()) yield return v;
    }
}

class IteratorPattern
{
    static void Main()
    {
        // Custom range
        Console.WriteLine("Even numbers 2-20:");
        foreach (int n in new NumberRange(2, 20, 2))
            Console.Write($"{n} ");

        Console.WriteLine("\n\nMultiples of 3 from 3-30:");
        foreach (int n in new NumberRange(3, 30, 3))
            Console.Write($"{n} ");

        // Fibonacci (take first 15)
        Console.WriteLine("\n\nFirst 15 Fibonacci numbers:");
        int count = 0;
        foreach (long fib in InfiniteSequence.Fibonacci())
        {
            Console.Write($"{fib} ");
            if (++count == 15) break;
        }

        // First 10 primes
        Console.WriteLine("\n\nFirst 10 primes:");
        count = 0;
        foreach (int prime in InfiniteSequence.Primes())
        {
            Console.Write($"{prime} ");
            if (++count == 10) break;
        }

        // Tree in-order
        Console.WriteLine("\n\nBST In-Order traversal:");
        BinaryTree tree = new BinaryTree(5)
        {
            Left = new BinaryTree(3) { Left = new BinaryTree(1), Right = new BinaryTree(4) },
            Right = new BinaryTree(8) { Left = new BinaryTree(7), Right = new BinaryTree(9) }
        };
        foreach (int v in tree.InOrder())
            Console.Write($"{v} ");
        Console.WriteLine();
    }
}
