using System;

class CircularQueue<T>
{
    private T[] items;
    private int front, rear, count, capacity;

    public CircularQueue(int capacity)
    {
        this.capacity = capacity;
        items = new T[capacity];
        front = 0; rear = -1; count = 0;
    }

    public bool IsEmpty => count == 0;
    public bool IsFull => count == capacity;
    public int Count => count;

    public void Enqueue(T item)
    {
        if (IsFull) throw new InvalidOperationException("Queue is full.");
        rear = (rear + 1) % capacity;
        items[rear] = item;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty.");
        T item = items[front];
        front = (front + 1) % capacity;
        count--;
        return item;
    }

    public T Peek() => IsEmpty ? throw new InvalidOperationException("Queue is empty.") : items[front];

    public void Print()
    {
        Console.Write("Queue (front->rear): ");
        for (int i = 0; i < count; i++)
            Console.Write($"{items[(front + i) % capacity]} ");
        Console.WriteLine();
    }
}

class QueueImplementation
{
    // Simulate a print queue
    static void SimulatePrintQueue()
    {
        Console.WriteLine("\n--- Print Queue Simulation ---");
        CircularQueue<string> printQueue = new CircularQueue<string>(5);

        string[] jobs = { "Doc1.pdf", "Report.docx", "Image.png", "Spreadsheet.xlsx" };
        foreach (string job in jobs)
        {
            printQueue.Enqueue(job);
            Console.WriteLine($"Added to queue: {job}");
        }

        Console.WriteLine();
        while (!printQueue.IsEmpty)
        {
            string job = printQueue.Dequeue();
            Console.WriteLine($"Printing: {job}");
        }
    }

    static void Main()
    {
        CircularQueue<int> queue = new CircularQueue<int>(5);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        queue.Print();

        Console.WriteLine($"Dequeue: {queue.Dequeue()}");
        queue.Enqueue(40);
        queue.Enqueue(50);
        queue.Print();
        Console.WriteLine($"Front: {queue.Peek()}, Count: {queue.Count}");

        SimulatePrintQueue();
    }
}
