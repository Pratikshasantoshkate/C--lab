using System;
using System.Threading.Tasks;
using System.Collections.Generic;

class AsyncAwait
{
    // Simulated async operations
    static async Task<string> FetchUserAsync(int id)
    {
        await Task.Delay(500); // Simulate network call
        return $"User_{id}: Alice";
    }

    static async Task<int> CalculateAsync(int n)
    {
        await Task.Delay(300);
        int sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        return sum;
    }

    static async Task<List<string>> FetchMultipleUsersAsync(int[] ids)
    {
        var tasks = new List<Task<string>>();
        foreach (int id in ids)
            tasks.Add(FetchUserAsync(id));

        string[] results = await Task.WhenAll(tasks);
        return new List<string>(results);
    }

    static async Task ProcessWithProgressAsync()
    {
        Console.WriteLine("Processing items...");
        for (int i = 1; i <= 5; i++)
        {
            await Task.Delay(200);
            Console.WriteLine($"  Processed item {i}/5");
        }
    }

    static async Task Main()
    {
        Console.WriteLine("=== Async/Await Demo ===\n");

        // Single async call
        Console.WriteLine("Fetching user...");
        string user = await FetchUserAsync(1);
        Console.WriteLine($"Got: {user}");

        // Async calculation
        Console.WriteLine("\nCalculating sum of 1..100...");
        int sum = await CalculateAsync(100);
        Console.WriteLine($"Sum = {sum}");

        // Parallel async calls
        Console.WriteLine("\nFetching multiple users in parallel...");
        var start = DateTime.Now;
        var users = await FetchMultipleUsersAsync(new[] { 1, 2, 3, 4, 5 });
        var elapsed = (DateTime.Now - start).TotalMilliseconds;
        Console.WriteLine($"Fetched {users.Count} users in {elapsed:F0}ms:");
        users.ForEach(u => Console.WriteLine($"  {u}"));

        // Progress reporting
        Console.WriteLine();
        await ProcessWithProgressAsync();
        Console.WriteLine("All done!");
    }
}
