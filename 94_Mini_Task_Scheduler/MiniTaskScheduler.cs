using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

// Scheduled task
class ScheduledTask
{
    public string Name { get; }
    public TimeSpan Interval { get; }
    public Action Action { get; }
    public bool IsRecurring { get; }
    public DateTime NextRun { get; set; }
    public int RunCount { get; set; }
    public bool IsEnabled { get; set; } = true;

    public ScheduledTask(string name, TimeSpan interval, Action action, bool recurring = true, DateTime? firstRun = null)
    {
        Name = name;
        Interval = interval;
        Action = action;
        IsRecurring = recurring;
        NextRun = firstRun ?? DateTime.UtcNow + interval;
    }

    public override string ToString() =>
        $"[{Name}] Interval:{Interval.TotalMilliseconds}ms | Runs:{RunCount} | Next:{NextRun:HH:mm:ss.fff}";
}

// Mini task scheduler
class MiniTaskScheduler
{
    private List<ScheduledTask> tasks = new List<ScheduledTask>();
    private CancellationTokenSource cts = new CancellationTokenSource();
    private Task schedulerTask;
    private readonly object lockObj = new object();

    public void AddTask(ScheduledTask task)
    {
        lock (lockObj) tasks.Add(task);
        Console.WriteLine($"  [Scheduler] Added task: {task.Name}");
    }

    public void RemoveTask(string name)
    {
        lock (lockObj) tasks.RemoveAll(t => t.Name == name);
        Console.WriteLine($"  [Scheduler] Removed task: {name}");
    }

    public void Start()
    {
        Console.WriteLine("  [Scheduler] Starting...");
        schedulerTask = Task.Run(async () =>
        {
            while (!cts.Token.IsCancellationRequested)
            {
                DateTime now = DateTime.UtcNow;
                List<ScheduledTask> due;

                lock (lockObj)
                    due = tasks.Where(t => t.IsEnabled && t.NextRun <= now).ToList();

                foreach (var task in due)
                {
                    try
                    {
                        Console.WriteLine($"  [Scheduler] Running: {task.Name} (run #{task.RunCount + 1})");
                        task.Action();
                        task.RunCount++;

                        if (task.IsRecurring)
                            task.NextRun = DateTime.UtcNow + task.Interval;
                        else
                        {
                            lock (lockObj) tasks.Remove(task);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  [Scheduler] Task '{task.Name}' failed: {ex.Message}");
                    }
                }

                await Task.Delay(10, cts.Token).ContinueWith(_ => { });
            }
        });
    }

    public void Stop()
    {
        cts.Cancel();
        schedulerTask?.Wait(1000);
        Console.WriteLine("  [Scheduler] Stopped.");
    }

    public void PrintStatus()
    {
        Console.WriteLine("\n  --- Scheduler Status ---");
        lock (lockObj)
        {
            if (tasks.Count == 0) { Console.WriteLine("  No tasks."); return; }
            tasks.ForEach(t => Console.WriteLine($"  {t}"));
        }
    }
}

class MiniTaskSchedulerApp
{
    static int heartbeatCount = 0;
    static int cleanupCount = 0;
    static int reportCount = 0;

    static void Main()
    {
        Console.WriteLine("=== Mini Task Scheduler ===\n");

        MiniTaskScheduler scheduler = new MiniTaskScheduler();

        // Add recurring tasks
        scheduler.AddTask(new ScheduledTask(
            "Heartbeat",
            TimeSpan.FromMilliseconds(200),
            () => Console.WriteLine($"    ♥ Heartbeat #{++heartbeatCount}")
        ));

        scheduler.AddTask(new ScheduledTask(
            "Cleanup",
            TimeSpan.FromMilliseconds(500),
            () => Console.WriteLine($"    🧹 Cleanup #{++cleanupCount} - Freed memory")
        ));

        scheduler.AddTask(new ScheduledTask(
            "Report",
            TimeSpan.FromMilliseconds(700),
            () => Console.WriteLine($"    📊 Report #{++reportCount} - Stats generated")
        ));

        // One-time task
        scheduler.AddTask(new ScheduledTask(
            "OneTimeAlert",
            TimeSpan.FromMilliseconds(300),
            () => Console.WriteLine("    🔔 One-time alert fired!"),
            recurring: false
        ));

        scheduler.Start();
        Console.WriteLine("\n  Running for 2 seconds...\n");
        Thread.Sleep(2000);

        scheduler.PrintStatus();

        Console.WriteLine("\n  Removing 'Cleanup' task...");
        scheduler.RemoveTask("Cleanup");

        Thread.Sleep(500);
        scheduler.Stop();

        Console.WriteLine($"\n  Final counts - Heartbeat:{heartbeatCount}, Cleanup:{cleanupCount}, Report:{reportCount}");
    }
}
