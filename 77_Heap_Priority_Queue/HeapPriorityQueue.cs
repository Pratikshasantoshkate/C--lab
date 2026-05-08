using System;
using System.Collections.Generic;

// Min-Heap implementation
class MinHeap<T> where T : IComparable<T>
{
    private List<T> heap = new List<T>();

    public int Count => heap.Count;
    public bool IsEmpty => heap.Count == 0;
    public T Peek() => heap.Count > 0 ? heap[0] : throw new InvalidOperationException("Heap is empty.");

    public void Insert(T item)
    {
        heap.Add(item);
        HeapifyUp(heap.Count - 1);
    }

    public T ExtractMin()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");
        T min = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        if (!IsEmpty) HeapifyDown(0);
        return min;
    }

    private void HeapifyUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (heap[i].CompareTo(heap[parent]) < 0)
            {
                (heap[i], heap[parent]) = (heap[parent], heap[i]);
                i = parent;
            }
            else break;
        }
    }

    private void HeapifyDown(int i)
    {
        int n = heap.Count;
        while (true)
        {
            int smallest = i, left = 2 * i + 1, right = 2 * i + 2;
            if (left < n && heap[left].CompareTo(heap[smallest]) < 0) smallest = left;
            if (right < n && heap[right].CompareTo(heap[smallest]) < 0) smallest = right;
            if (smallest == i) break;
            (heap[i], heap[smallest]) = (heap[smallest], heap[i]);
            i = smallest;
        }
    }
}

// Priority Queue with custom priority
class PriorityQueue<T>
{
    private MinHeap<(int priority, int seq, T item)> heap = new MinHeap<(int, int, T)>();
    private int sequence = 0;

    public void Enqueue(T item, int priority) => heap.Insert((priority, sequence++, item));
    public T Dequeue() => heap.ExtractMin().item;
    public T Peek() => heap.Peek().item;
    public int Count => heap.Count;
    public bool IsEmpty => heap.IsEmpty;
}

class HeapPriorityQueue
{
    // Heap sort
    static int[] HeapSort(int[] arr)
    {
        MinHeap<int> heap = new MinHeap<int>();
        foreach (int n in arr) heap.Insert(n);
        int[] sorted = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++) sorted[i] = heap.ExtractMin();
        return sorted;
    }

    // K smallest elements
    static int[] KSmallest(int[] arr, int k)
    {
        MinHeap<int> heap = new MinHeap<int>();
        foreach (int n in arr) heap.Insert(n);
        int[] result = new int[k];
        for (int i = 0; i < k; i++) result[i] = heap.ExtractMin();
        return result;
    }

    static void Main()
    {
        // Min heap
        Console.WriteLine("=== Min Heap ===");
        MinHeap<int> heap = new MinHeap<int>();
        int[] nums = { 5, 3, 8, 1, 9, 2, 7 };
        foreach (int n in nums) heap.Insert(n);
        Console.Write("Extract order: ");
        while (!heap.IsEmpty) Console.Write($"{heap.ExtractMin()} ");

        // Heap sort
        Console.WriteLine("\n\n=== Heap Sort ===");
        int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
        int[] sorted = HeapSort(arr);
        Console.WriteLine($"Original: [{string.Join(", ", arr)}]");
        Console.WriteLine($"Sorted:   [{string.Join(", ", sorted)}]");

        // K smallest
        Console.WriteLine($"\n3 smallest: [{string.Join(", ", KSmallest(arr, 3))}]");

        // Priority Queue
        Console.WriteLine("\n=== Priority Queue (Task Scheduler) ===");
        PriorityQueue<string> taskQueue = new PriorityQueue<string>();
        taskQueue.Enqueue("Low priority task", 3);
        taskQueue.Enqueue("Critical bug fix", 1);
        taskQueue.Enqueue("Medium task", 2);
        taskQueue.Enqueue("Another critical", 1);
        taskQueue.Enqueue("Nice to have", 5);

        Console.WriteLine("Processing tasks by priority:");
        while (!taskQueue.IsEmpty)
            Console.WriteLine($"  Processing: {taskQueue.Dequeue()}");
    }
}
