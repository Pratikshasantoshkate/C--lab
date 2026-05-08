using System;
using System.Collections.Generic;
using System.Linq;

class ListsAndCollections
{
    static void Main()
    {
        // List<T>
        List<string> fruits = new List<string> { "Apple", "Banana", "Cherry" };
        fruits.Add("Date");
        fruits.Insert(1, "Avocado");
        fruits.Remove("Banana");

        Console.WriteLine("Fruits List:");
        fruits.ForEach(f => Console.WriteLine($"  {f}"));

        // Dictionary<K,V>
        Console.WriteLine("\nDictionary - Student Scores:");
        Dictionary<string, int> scores = new Dictionary<string, int>
        {
            { "Alice", 92 },
            { "Bob", 85 },
            { "Charlie", 78 }
        };
        scores["Diana"] = 95;

        foreach (var kvp in scores.OrderByDescending(x => x.Value))
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

        // HashSet<T>
        Console.WriteLine("\nHashSet (unique values):");
        HashSet<int> set = new HashSet<int> { 1, 2, 3, 2, 4, 3, 5 };
        Console.WriteLine(string.Join(", ", set));

        // Queue<T>
        Console.WriteLine("\nQueue (FIFO):");
        Queue<string> queue = new Queue<string>();
        queue.Enqueue("Task 1");
        queue.Enqueue("Task 2");
        queue.Enqueue("Task 3");
        while (queue.Count > 0)
            Console.WriteLine($"  Processing: {queue.Dequeue()}");

        // Stack<T>
        Console.WriteLine("\nStack (LIFO):");
        Stack<string> stack = new Stack<string>();
        stack.Push("Page 1");
        stack.Push("Page 2");
        stack.Push("Page 3");
        while (stack.Count > 0)
            Console.WriteLine($"  Back to: {stack.Pop()}");
    }
}
