using System;
using System.Threading;
using System.Collections.Generic;

class Multithreading
{
    private static int counter = 0;
    private static readonly object lockObj = new object();
    private static SemaphoreSlim semaphore = new SemaphoreSlim(3); // Max 3 concurrent

    static void PrintNumbers(object state)
    {
        string name = (string)state;
        for (int i = 1; i <= 5; i++)
        {
            Thread.Sleep(100);
            Console.WriteLine($"  [{name}] {i}");
        }
    }

    static void IncrementCounter(object state)
    {
        string name = (string)state;
        for (int i = 0; i < 1000; i++)
        {
            lock (lockObj)
            {
                counter++;
            }
        }
        Console.WriteLine($"  [{name}] done. Counter: {counter}");
    }

    static void AccessResource(int id)
    {
        semaphore.Wait();
        try
        {
            Console.WriteLine($"  Thread {id} accessing resource...");
            Thread.Sleep(200);
            Console.WriteLine($"  Thread {id} done.");
        }
        finally
        {
            semaphore.Release();
        }
    }

    static void Main()
    {
        // Basic threading
        Console.WriteLine("=== Basic Threading ===");
        Thread t1 = new Thread(PrintNumbers);
        Thread t2 = new Thread(PrintNumbers);
        t1.Start("Thread-A");
        t2.Start("Thread-B");
        t1.Join();
        t2.Join();

        // Thread safety with lock
        Console.WriteLine("\n=== Thread Safety (Lock) ===");
        counter = 0;
        Thread[] threads = new Thread[5];
        for (int i = 0; i < 5; i++)
        {
            int idx = i;
            threads[i] = new Thread(IncrementCounter);
            threads[i].Start($"T{idx}");
        }
        foreach (Thread t in threads) t.Join();
        Console.WriteLine($"Final counter (expected 5000): {counter}");

        // Semaphore
        Console.WriteLine("\n=== Semaphore (max 3 concurrent) ===");
        List<Thread> semThreads = new List<Thread>();
        for (int i = 1; i <= 6; i++)
        {
            int id = i;
            Thread t = new Thread(() => AccessResource(id));
            semThreads.Add(t);
            t.Start();
        }
        semThreads.ForEach(t => t.Join());

        // ThreadPool
        Console.WriteLine("\n=== ThreadPool ===");
        for (int i = 1; i <= 4; i++)
        {
            int taskId = i;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Console.WriteLine($"  ThreadPool task {taskId} on thread {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(50);
            });
        }
        Thread.Sleep(500); // Wait for pool tasks
        Console.WriteLine("All done.");
    }
}
