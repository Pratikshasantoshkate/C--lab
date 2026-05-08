using System;
using System.Collections.Generic;
using System.Threading;

// Token Bucket Rate Limiter
class TokenBucketRateLimiter
{
    private double tokens;
    private double maxTokens;
    private double refillRate; // tokens per second
    private DateTime lastRefill;
    private readonly object lockObj = new object();

    public TokenBucketRateLimiter(double maxTokens, double refillRatePerSecond)
    {
        this.maxTokens = maxTokens;
        this.refillRate = refillRatePerSecond;
        tokens = maxTokens;
        lastRefill = DateTime.UtcNow;
    }

    private void Refill()
    {
        DateTime now = DateTime.UtcNow;
        double elapsed = (now - lastRefill).TotalSeconds;
        tokens = Math.Min(maxTokens, tokens + elapsed * refillRate);
        lastRefill = now;
    }

    public bool TryConsume(double cost = 1)
    {
        lock (lockObj)
        {
            Refill();
            if (tokens >= cost)
            {
                tokens -= cost;
                return true;
            }
            return false;
        }
    }

    public double AvailableTokens { get { lock (lockObj) { Refill(); return tokens; } } }
}

// Sliding Window Rate Limiter
class SlidingWindowRateLimiter
{
    private Queue<DateTime> requests = new Queue<DateTime>();
    private int maxRequests;
    private TimeSpan window;
    private readonly object lockObj = new object();

    public SlidingWindowRateLimiter(int maxRequests, TimeSpan window)
    {
        this.maxRequests = maxRequests;
        this.window = window;
    }

    public bool TryRequest(string clientId = "")
    {
        lock (lockObj)
        {
            DateTime now = DateTime.UtcNow;
            DateTime cutoff = now - window;

            // Remove expired requests
            while (requests.Count > 0 && requests.Peek() < cutoff)
                requests.Dequeue();

            if (requests.Count < maxRequests)
            {
                requests.Enqueue(now);
                return true;
            }
            return false;
        }
    }

    public int CurrentCount => requests.Count;
}

// Fixed Window Rate Limiter
class FixedWindowRateLimiter
{
    private int count;
    private int maxRequests;
    private DateTime windowStart;
    private TimeSpan windowSize;
    private readonly object lockObj = new object();

    public FixedWindowRateLimiter(int maxRequests, TimeSpan windowSize)
    {
        this.maxRequests = maxRequests;
        this.windowSize = windowSize;
        windowStart = DateTime.UtcNow;
        count = 0;
    }

    public bool TryRequest()
    {
        lock (lockObj)
        {
            DateTime now = DateTime.UtcNow;
            if (now - windowStart >= windowSize)
            {
                windowStart = now;
                count = 0;
            }
            if (count < maxRequests)
            {
                count++;
                return true;
            }
            return false;
        }
    }
}

class RateLimiter
{
    static void SimulateRequests(string name, Func<bool> tryRequest, int totalRequests, int delayMs = 50)
    {
        Console.WriteLine($"\n--- {name} ---");
        int allowed = 0, denied = 0;

        for (int i = 1; i <= totalRequests; i++)
        {
            bool result = tryRequest();
            string status = result ? "ALLOWED" : "DENIED ";
            Console.WriteLine($"  Request {i,2}: {status}");
            if (result) allowed++; else denied++;
            Thread.Sleep(delayMs);
        }

        Console.WriteLine($"  Summary: {allowed} allowed, {denied} denied");
    }

    static void Main()
    {
        Console.WriteLine("=== Rate Limiter Demos ===");

        // Token Bucket: 5 tokens, refill 2/sec
        var tokenBucket = new TokenBucketRateLimiter(5, 2);
        SimulateRequests("Token Bucket (5 max, 2/sec refill)", () => tokenBucket.TryConsume(), 10, 100);

        // Sliding Window: 3 requests per 500ms
        var slidingWindow = new SlidingWindowRateLimiter(3, TimeSpan.FromMilliseconds(500));
        SimulateRequests("Sliding Window (3 per 500ms)", () => slidingWindow.TryRequest(), 8, 80);

        // Fixed Window: 4 requests per 400ms
        var fixedWindow = new FixedWindowRateLimiter(4, TimeSpan.FromMilliseconds(400));
        SimulateRequests("Fixed Window (4 per 400ms)", () => fixedWindow.TryRequest(), 10, 60);
    }
}
