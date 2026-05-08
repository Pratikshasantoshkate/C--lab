using System;
using System.Collections.Generic;

// Subject interface
interface IDatabase
{
    string Query(string sql);
    void Execute(string sql);
}

// Real subject
class RealDatabase : IDatabase
{
    private string connectionString;

    public RealDatabase(string connStr)
    {
        connectionString = connStr;
        Console.WriteLine($"  [DB] Connected to: {connStr}");
    }

    public string Query(string sql)
    {
        Console.WriteLine($"  [DB] Executing query: {sql}");
        return $"Result of: {sql}";
    }

    public void Execute(string sql)
    {
        Console.WriteLine($"  [DB] Executing: {sql}");
    }
}

// Proxy with caching and access control
class DatabaseProxy : IDatabase
{
    private RealDatabase realDb;
    private string connectionString;
    private Dictionary<string, string> cache = new Dictionary<string, string>();
    private HashSet<string> allowedUsers;
    private string currentUser;

    public DatabaseProxy(string connStr, string user, HashSet<string> allowedUsers)
    {
        connectionString = connStr;
        currentUser = user;
        this.allowedUsers = allowedUsers;
    }

    private bool IsAuthorized() => allowedUsers.Contains(currentUser);

    private RealDatabase GetDatabase()
    {
        if (realDb == null)
        {
            Console.WriteLine("  [Proxy] Lazy-initializing database connection...");
            realDb = new RealDatabase(connectionString);
        }
        return realDb;
    }

    public string Query(string sql)
    {
        if (!IsAuthorized())
        {
            Console.WriteLine($"  [Proxy] Access denied for user '{currentUser}'");
            return null;
        }

        if (cache.ContainsKey(sql))
        {
            Console.WriteLine($"  [Proxy] Cache hit for: {sql}");
            return cache[sql];
        }

        string result = GetDatabase().Query(sql);
        cache[sql] = result;
        Console.WriteLine($"  [Proxy] Cached result for: {sql}");
        return result;
    }

    public void Execute(string sql)
    {
        if (!IsAuthorized())
        {
            Console.WriteLine($"  [Proxy] Write access denied for user '{currentUser}'");
            return;
        }
        cache.Clear(); // Invalidate cache on write
        GetDatabase().Execute(sql);
    }
}

class ProxyPattern
{
    static void Main()
    {
        Console.WriteLine("=== Database Proxy Pattern ===\n");

        HashSet<string> admins = new HashSet<string> { "admin", "alice" };

        // Authorized user
        Console.WriteLine("--- Admin user ---");
        IDatabase adminDb = new DatabaseProxy("Server=prod;DB=main", "admin", admins);
        string r1 = adminDb.Query("SELECT * FROM users");
        Console.WriteLine($"  Got: {r1}");

        // Cache hit
        Console.WriteLine("\nSecond query (should hit cache):");
        string r2 = adminDb.Query("SELECT * FROM users");
        Console.WriteLine($"  Got: {r2}");

        // Write operation
        Console.WriteLine("\nWrite operation:");
        adminDb.Execute("INSERT INTO users VALUES (...)");

        // Unauthorized user
        Console.WriteLine("\n--- Unauthorized user ---");
        IDatabase guestDb = new DatabaseProxy("Server=prod;DB=main", "guest", admins);
        guestDb.Query("SELECT * FROM users");
        guestDb.Execute("DROP TABLE users");

        // Lazy initialization demo
        Console.WriteLine("\n--- Lazy initialization ---");
        IDatabase lazyDb = new DatabaseProxy("Server=dev;DB=test", "alice", admins);
        Console.WriteLine("  Proxy created, no DB connection yet.");
        Console.WriteLine("  Making first query...");
        lazyDb.Query("SELECT 1");
    }
}
