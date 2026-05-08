using System;
using System.Collections.Generic;

// Generic class
class Pair<T1, T2>
{
    public T1 First { get; set; }
    public T2 Second { get; set; }

    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    public override string ToString() => $"({First}, {Second})";
}

// Generic stack implementation
class GenericStack<T>
{
    private List<T> items = new List<T>();

    public void Push(T item) => items.Add(item);

    public T Pop()
    {
        if (items.Count == 0) throw new InvalidOperationException("Stack is empty.");
        T item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    public T Peek() => items.Count > 0 ? items[items.Count - 1]
                                        : throw new InvalidOperationException("Stack is empty.");

    public int Count => items.Count;
    public bool IsEmpty => items.Count == 0;
}

// Generic method
class Generics
{
    static T Max<T>(T a, T b) where T : IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;

    static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    static void PrintArray<T>(T[] arr)
    {
        Console.Write("[");
        Console.Write(string.Join(", ", arr));
        Console.WriteLine("]");
    }

    static void Main()
    {
        // Generic Pair
        var pair1 = new Pair<string, int>("Alice", 30);
        var pair2 = new Pair<double, bool>(3.14, true);
        Console.WriteLine($"Pair 1: {pair1}");
        Console.WriteLine($"Pair 2: {pair2}");

        // Generic Max
        Console.WriteLine($"\nMax(10, 20) = {Max(10, 20)}");
        Console.WriteLine($"Max(3.14, 2.71) = {Max(3.14, 2.71)}");
        Console.WriteLine($"Max(\"apple\", \"banana\") = {Max("apple", "banana")}");

        // Generic Swap
        int x = 5, y = 10;
        Console.WriteLine($"\nBefore swap: x={x}, y={y}");
        Swap(ref x, ref y);
        Console.WriteLine($"After swap:  x={x}, y={y}");

        // Generic Stack
        Console.WriteLine("\nGeneric Stack:");
        GenericStack<string> stack = new GenericStack<string>();
        stack.Push("First");
        stack.Push("Second");
        stack.Push("Third");
        Console.WriteLine($"Count: {stack.Count}, Peek: {stack.Peek()}");
        while (!stack.IsEmpty)
            Console.WriteLine($"  Popped: {stack.Pop()}");

        // Generic arrays
        int[] ints = { 1, 2, 3, 4, 5 };
        string[] strs = { "a", "b", "c" };
        Console.Write("\nInt array: "); PrintArray(ints);
        Console.Write("String array: "); PrintArray(strs);
    }
}
