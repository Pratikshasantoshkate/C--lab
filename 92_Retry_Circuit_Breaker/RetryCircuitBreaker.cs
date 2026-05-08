using System;
using System.Threading;
using System.Threading.Tasks;

// Retry policy
class RetryPolicy
{
    private int maxRetries;
    private TimeSpan delay;
    private bool exponentialBackoff;

    public RetryPolicy(int maxRetries, TimeSpan delay, bool exponentialBackoff = false)
    {
        this.maxRetries = maxRetries;
        this.delay = delay;
        this.exponentialBackoff = exponentialBackoff;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action, string operationName = "Operation")
    {
        int attempt = 0;
        while (true)
        {
            try
            {
                attempt++;
                Console.WriteLine($"  [{operationName}] Attempt {attempt}...");
                return await action();
            }
            catch (Exception ex) when (attempt <= maxRetries)
            {
                TimeSpan waitTime = exponentialBackoff
                    ? TimeSpan.FromMilliseconds(delay.TotalMilliseconds * Math.Pow(2, attempt - 1))
                    : delay;
                Console.WriteLine($"  [{operationName}] Failed: {ex.Message}. Retrying in {waitTime.TotalMilliseconds}ms...");
                await Task.Delay(waitTime);
            }
        }
    }
}

// Circuit Breaker states
enum CircuitState { Closed, Open, HalfOpen }

class CircuitBreaker
{
    private CircuitState state = CircuitState.Closed;
    private int failureCount = 0;
    private int failureThreshold;
    private int successThreshold;
    private int successCount = 0;
    private DateTime openedAt;
    private TimeSpan timeout;
    private readonly object lockObj = new object();

    public CircuitState State => state;

    public CircuitBreaker(int failureThreshold = 3, TimeSpan? timeout = null, int successThreshold = 2)
    {
        this.failureThreshold = failureThreshold;
        this.timeout = timeout ?? TimeSpan.FromSeconds(5);
        this.successThreshold = successThreshold;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        lock (lockObj)
        {
            if (state == CircuitState.Open)
            {
                if (DateTime.UtcNow - openedAt >= timeout)
                {
                    state = CircuitState.HalfOpen;
                    successCount = 0;
                    Console.WriteLine($"  [Circuit] State: HALF-OPEN (testing...)");
                }
                else
                {
                    throw new InvalidOperationException($"Circuit is OPEN. Retry after {(timeout - (DateTime.UtcNow - openedAt)).TotalSeconds:F1}s");
                }
            }
        }

        try
        {
            T result = await action();
            lock (lockObj)
            {
                if (state == CircuitState.HalfOpen)
                {
                    successCount++;
                    if (successCount >= successThreshold)
                    {
                        state = CircuitState.Closed;
                        failureCount = 0;
                        Console.WriteLine("  [Circuit] State: CLOSED (recovered)");
                    }
                }
                else
                {
                    failureCount = 0;
                }
            }
            return result;
        }
        catch (Exception)
        {
            lock (lockObj)
            {
                failureCount++;
                Console.WriteLine($"  [Circuit] Failure {failureCount}/{failureThreshold}");
                if (failureCount >= failureThreshold)
                {
                    state = CircuitState.Open;
                    openedAt = DateTime.UtcNow;
                    Console.WriteLine("  [Circuit] State: OPEN (tripped!)");
                }
            }
            throw;
        }
    }
}

class RetryCircuitBreaker
{
    static int callCount = 0;

    static async Task<string> UnreliableService()
    {
        callCount++;
        await Task.Delay(50);
        if (callCount <= 3 || (callCount >= 6 && callCount <= 7))
            throw new Exception("Service unavailable");
        return $"Success on call #{callCount}";
    }

    static async Task Main()
    {
        Console.WriteLine("=== Retry Policy ===\n");
        callCount = 0;
        RetryPolicy retry = new RetryPolicy(maxRetries: 4, delay: TimeSpan.FromMilliseconds(100), exponentialBackoff: true);

        try
        {
            string result = await retry.ExecuteAsync(UnreliableService, "API Call");
            Console.WriteLine($"  Result: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  All retries exhausted: {ex.Message}");
        }

        Console.WriteLine("\n=== Circuit Breaker ===\n");
        callCount = 0;
        CircuitBreaker cb = new CircuitBreaker(failureThreshold: 3, timeout: TimeSpan.FromMilliseconds(500));

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"\nRequest {i} (Circuit: {cb.State}):");
            try
            {
                string result = await cb.ExecuteAsync(UnreliableService);
                Console.WriteLine($"  Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }

            if (i == 5)
            {
                Console.WriteLine("  (Waiting for circuit timeout...)");
                await Task.Delay(600);
            }
        }
    }
}
