using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

class ConcurrencyTasks
{
    // Simulate async work
    static async Task<int> ComputeAsync(int id, int delayMs)
    {
        await Task.Delay(delayMs);
        int result = id * id;
        Console.WriteLine($"  Task {id} completed: {result}");
        return result;
    }

    // Parallel data processing
    static async Task<List<string>> ProcessItemsAsync(List<int> items)
    {
        var tasks = items.Select(async item =>
        {
            await Task.Delay(item * 10);
            return $"Processed-{item}";
        });
        return (await Task.WhenAll(tasks)).ToList();
    }

    // Cancellation token demo
    static async Task LongRunningTask(CancellationToken ct)
    {
        for (int i = 0; i < 10; i++)
        {
            ct.ThrowIfCancellationRequested();
            Console.WriteLine($"  Step {i + 1}/10...");
            await Task.Delay(100, ct);
        }
        Console.WriteLine("  Task completed!");
    }

    // Parallel.ForEach
    static void ParallelProcessing()
    {
        int[] data = Enumerable.Range(1, 8).ToArray();
        int[] results = new int[data.Length];

        Console.WriteLine("Parallel.ForEach processing:");
        Parallel.ForEach(data, (item, state, index) =>
        {
            Thread.Sleep(50);
            results[index] = item * item;
            Console.WriteLine($"  [{Thread.CurrentThread.ManagedThreadId}] {item}^2 = {item * item}");
        });

        Console.WriteLine($"Results: [{string.Join(", ", results)}]");
    }

    // Task continuation
    static async Task TaskContinuation()
    {
        Console.WriteLine("\nTask continuation chain:");
        int result = await Task.Run(() => { Console.WriteLine("  Step 1: Fetch data"); return 10; })
            .ContinueWith(t => { Console.WriteLine($"  Step 2: Process {t.Result}"); return t.Result * 2; })
            .ContinueWith(t => { Console.WriteLine($"  Step 3: Format {t.Result}"); return t.Result + 5; });
        Console.WriteLine($"  Final result: {result}");
    }

    static async Task Main()
    {
        Console.WriteLine("=== Task.WhenAll (parallel) ===");
        var start = DateTime.Now;
        var tasks = new[] { ComputeAsync(1, 300), ComputeAsync(2, 200), ComputeAsync(3, 100) };
        int[] results = await Task.WhenAll(tasks);
        Console.WriteLine($"All done in {(DateTime.Now - start).TotalMilliseconds:F0}ms. Sum: {results.Sum()}");

        Console.WriteLine("\n=== Task.WhenAny (first to finish) ===");
        var raceTasks = new[] { ComputeAsync(10, 500), ComputeAsync(20, 100), ComputeAsync(30, 300) };
        Task<int> winner = await Task.WhenAny(raceTasks);
        Console.WriteLine($"First result: {await winner}");

        Console.WriteLine("\n=== Cancellation ===");
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.CancelAfter(350); // Cancel after 350ms
        try
        {
            await LongRunningTask(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  Task was cancelled!");
        }

        Console.WriteLine("\n=== Parallel Processing ===");
        ParallelProcessing();

        await TaskContinuation();
    }
}
