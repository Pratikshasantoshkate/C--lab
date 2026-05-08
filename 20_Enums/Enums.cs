using System;

enum DayOfWeek
{
    Monday = 1, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
}

enum TrafficLight
{
    Red,
    Yellow,
    Green
}

[Flags]
enum Permissions
{
    None    = 0,
    Read    = 1,
    Write   = 2,
    Execute = 4,
    All     = Read | Write | Execute
}

class Enums
{
    static string GetTrafficAction(TrafficLight light) => light switch
    {
        TrafficLight.Red    => "Stop!",
        TrafficLight.Yellow => "Slow down!",
        TrafficLight.Green  => "Go!",
        _                   => "Unknown signal"
    };

    static void Main()
    {
        // Basic enum usage
        DayOfWeek today = DayOfWeek.Wednesday;
        Console.WriteLine($"Today is: {today} (value: {(int)today})");

        Console.WriteLine("\nWeekdays:");
        foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
        {
            string type = day >= DayOfWeek.Saturday ? "Weekend" : "Weekday";
            Console.WriteLine($"  {(int)day}. {day} - {type}");
        }

        // Traffic light
        Console.WriteLine("\nTraffic Light Actions:");
        foreach (TrafficLight light in Enum.GetValues(typeof(TrafficLight)))
            Console.WriteLine($"  {light}: {GetTrafficAction(light)}");

        // Flags enum
        Console.WriteLine("\nPermissions (Flags):");
        Permissions userPerm = Permissions.Read | Permissions.Write;
        Console.WriteLine($"  User permissions: {userPerm}");
        Console.WriteLine($"  Has Read: {userPerm.HasFlag(Permissions.Read)}");
        Console.WriteLine($"  Has Execute: {userPerm.HasFlag(Permissions.Execute)}");

        Permissions adminPerm = Permissions.All;
        Console.WriteLine($"  Admin permissions: {adminPerm}");
    }
}
