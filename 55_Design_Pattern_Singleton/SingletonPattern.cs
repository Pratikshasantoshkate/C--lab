using System;
using System.Collections.Generic;

// Thread-safe Singleton
class Logger
{
    private static readonly Lazy<Logger> instance = new Lazy<Logger>(() => new Logger());
    private List<(DateTime time, string level, string message)> logs = new List<(DateTime, string, string)>();

    private Logger()
    {
        Console.WriteLine("[Logger] Instance created.");
    }

    public static Logger Instance => instance.Value;

    public void Log(string level, string message)
    {
        var entry = (DateTime.Now, level, message);
        logs.Add(entry);
        Console.WriteLine($"[{entry.Item1:HH:mm:ss}] [{level}] {message}");
    }

    public void Info(string msg) => Log("INFO ", msg);
    public void Warn(string msg) => Log("WARN ", msg);
    public void Error(string msg) => Log("ERROR", msg);

    public void PrintSummary()
    {
        Console.WriteLine($"\n--- Log Summary ({logs.Count} entries) ---");
        foreach (var (time, level, msg) in logs)
            Console.WriteLine($"  {time:HH:mm:ss} [{level}] {msg}");
    }
}

// Application Config Singleton
class AppConfig
{
    private static AppConfig _instance;
    private static readonly object _lock = new object();
    private Dictionary<string, string> settings = new Dictionary<string, string>();

    private AppConfig()
    {
        // Default settings
        settings["AppName"] = "MyApp";
        settings["Version"] = "1.0.0";
        settings["MaxConnections"] = "100";
        settings["Timeout"] = "30";
    }

    public static AppConfig Instance
    {
        get
        {
            if (_instance == null)
                lock (_lock)
                    if (_instance == null)
                        _instance = new AppConfig();
            return _instance;
        }
    }

    public string Get(string key) => settings.TryGetValue(key, out string val) ? val : null;
    public void Set(string key, string value) => settings[key] = value;
    public void PrintAll()
    {
        Console.WriteLine("\nApp Configuration:");
        foreach (var kvp in settings)
            Console.WriteLine($"  {kvp.Key} = {kvp.Value}");
    }
}

class SingletonPattern
{
    static void Main()
    {
        // Logger singleton
        Logger log1 = Logger.Instance;
        Logger log2 = Logger.Instance;
        Console.WriteLine($"Same instance: {ReferenceEquals(log1, log2)}");

        log1.Info("Application started");
        log2.Warn("Low memory warning");
        Logger.Instance.Error("Connection timeout");

        Logger.Instance.PrintSummary();

        // Config singleton
        AppConfig config = AppConfig.Instance;
        config.PrintAll();
        config.Set("MaxConnections", "200");
        Console.WriteLine($"\nUpdated MaxConnections: {AppConfig.Instance.Get("MaxConnections")}");
    }
}
