using System;
using System.Collections.Generic;
using System.Threading;

// Simple LRU Cache
class LRUCache<TKey, TValue>
{
    private int capacity;
    private Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>> map;
    private LinkedList<(TKey key, TValue value)> list;

    public LRUCache(int capacity)
    {
        this.capacity = capacity;
        map = new Dictionary<TKey, LinkedListNode<(TKey, TValue)>>();
        list = new LinkedList<(TKey, TValue)>();
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (map.TryGetValue(key, out var node))
        {
            list.Remove(node);
            list.AddFirst(node);
            value = node.Value.value;
            return true;
        }
        value = default;
        return false;
    }

    public void Put(TKey key, TValue value)
    {
        if (map.TryGetValue(key, out var existing))
        {
            list.Remove(existing);
            map.Remove(key);
        }
        else if (map.Count >= capacity)
        {
            var lru = list.Last;
            list.RemoveLast();
            map.Remove(lru.Value.key);
        }

        var node = list.AddFirst((key, value));
        map[key] = node;
    }

    public int Count => map.Count;
}

// Memoization decorator
class Memoizer<TIn, TOut>
{
    private Func<TIn, TOut> func;
    private Dictionary<TIn, TOut> cache = new Dictionary<TIn, TOut>();
    private int hits = 0, misses = 0;

    public Memoizer(Func<TIn, TOut> func) => this.func = func;

    public TOut Call(TIn input)
    {
        if (cache.TryGetValue(input, out TOut cached))
        {
            hits++;
            return cached;
        }
        misses++;
        TOut result = func(input);
        cache[input] = result;
        return result;
    }

    public void PrintStats() =>
        Console.WriteLine($"  Cache stats: {hits} hits, {misses} misses, {cache.Count} entries");
}

// TTL Cache (Time-To-Live)
class TTLCache<TKey, TValue>
{
    private Dictionary<TKey, (TValue value, DateTime expiry)> store = new Dictionary<TKey, (TValue, DateTime)>();
    private TimeSpan ttl;

    public TTLCache(TimeSpan ttl) => this.ttl = ttl;

    public void Set(TKey key, TValue value) => store[key] = (value, DateTime.Now + ttl);

    public bool TryGet(TKey key, out TValue value)
    {
        if (store.TryGetValue(key, out var entry) && DateTime.Now < entry.expiry)
        {
            value = entry.value;
            return true;
        }
        store.Remove(key);
        value = default;
        return false;
    }
}

class CachingMemoization
{
    static long SlowFibonacci(int n)
    {
        Thread.Sleep(1); // Simulate slow computation
        if (n <= 1) return n;
        return SlowFibonacci(n - 1) + SlowFibonacci(n - 2);
    }

    static void Main()
    {
        // LRU Cache
        Console.WriteLine("=== LRU Cache (capacity=3) ===");
        LRUCache<int, string> lru = new LRUCache<int, string>(3);
        lru.Put(1, "one");
        lru.Put(2, "two");
        lru.Put(3, "three");

        lru.TryGet(1, out string v1);
        Console.WriteLine($"Get 1: {v1}");

        lru.Put(4, "four"); // Evicts 2 (LRU)
        Console.WriteLine($"After adding 4 (evicts 2):");
        Console.WriteLine($"  Get 2: {(lru.TryGet(2, out string v2) ? v2 : "evicted")}");
        Console.WriteLine($"  Get 3: {(lru.TryGet(3, out string v3) ? v3 : "evicted")}");
        Console.WriteLine($"  Get 4: {(lru.TryGet(4, out string v4) ? v4 : "evicted")}");

        // Memoization
        Console.WriteLine("\n=== Memoized Fibonacci ===");
        var memoFib = new Memoizer<int, long>(n =>
        {
            if (n <= 1) return n;
            return n; // simplified for demo
        });

        // Better: use iterative with memoizer
        var fibCache = new Dictionary<int, long>();
        Func<int, long> fib = null;
        fib = n =>
        {
            if (n <= 1) return n;
            if (fibCache.ContainsKey(n)) return fibCache[n];
            return fibCache[n] = fib(n - 1) + fib(n - 2);
        };

        Console.Write("Fib(0-15): ");
        for (int i = 0; i <= 15; i++) Console.Write($"{fib(i)} ");
        Console.WriteLine($"\nCache size: {fibCache.Count}");

        // TTL Cache
        Console.WriteLine("\n=== TTL Cache (500ms TTL) ===");
        TTLCache<string, string> ttlCache = new TTLCache<string, string>(TimeSpan.FromMilliseconds(500));
        ttlCache.Set("user:1", "Alice");
        ttlCache.Set("user:2", "Bob");

        Console.WriteLine($"Immediate get user:1: {(ttlCache.TryGet("user:1", out string u1) ? u1 : "expired")}");
        Thread.Sleep(600);
        Console.WriteLine($"After 600ms get user:1: {(ttlCache.TryGet("user:1", out string u2) ? u2 : "expired")}");
    }
}
