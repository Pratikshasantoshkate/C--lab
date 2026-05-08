using System;
using System.Globalization;

class DateTimeOperations
{
    static int CalculateAge(DateTime birthDate)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }

    static int DaysUntilNextBirthday(DateTime birthDate)
    {
        DateTime today = DateTime.Today;
        DateTime nextBirthday = new DateTime(today.Year, birthDate.Month, birthDate.Day);
        if (nextBirthday < today) nextBirthday = nextBirthday.AddYears(1);
        return (nextBirthday - today).Days;
    }

    static void Main()
    {
        DateTime now = DateTime.Now;
        Console.WriteLine($"Current DateTime: {now}");
        Console.WriteLine($"Date only: {now:yyyy-MM-dd}");
        Console.WriteLine($"Time only: {now:HH:mm:ss}");
        Console.WriteLine($"Full format: {now:dddd, MMMM dd, yyyy}");
        Console.WriteLine($"Short: {now:d}");

        // Date arithmetic
        Console.WriteLine("\nDate Arithmetic:");
        Console.WriteLine($"  +30 days: {now.AddDays(30):yyyy-MM-dd}");
        Console.WriteLine($"  -1 year:  {now.AddYears(-1):yyyy-MM-dd}");
        Console.WriteLine($"  +6 months:{now.AddMonths(6):yyyy-MM-dd}");

        // TimeSpan
        DateTime start = new DateTime(2024, 1, 1);
        DateTime end = new DateTime(2024, 12, 31);
        TimeSpan duration = end - start;
        Console.WriteLine($"\nFrom {start:yyyy-MM-dd} to {end:yyyy-MM-dd}:");
        Console.WriteLine($"  Days: {duration.Days}");
        Console.WriteLine($"  Hours: {duration.TotalHours:F0}");

        // Age calculator
        DateTime[] birthDates = {
            new DateTime(1990, 5, 15),
            new DateTime(2000, 12, 25),
            new DateTime(1985, 3, 8)
        };

        Console.WriteLine("\nAge Calculator:");
        foreach (DateTime bd in birthDates)
        {
            Console.WriteLine($"  Born: {bd:yyyy-MM-dd} | Age: {CalculateAge(bd)} | Days until birthday: {DaysUntilNextBirthday(bd)}");
        }

        // Parse dates
        Console.WriteLine("\nDate Parsing:");
        string[] dateStrings = { "2024-06-15", "June 15, 2024", "15/06/2024" };
        string[] formats = { "yyyy-MM-dd", "MMMM dd, yyyy", "dd/MM/yyyy" };
        for (int i = 0; i < dateStrings.Length; i++)
        {
            if (DateTime.TryParseExact(dateStrings[i], formats[i], CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime parsed))
                Console.WriteLine($"  '{dateStrings[i]}' -> {parsed:dddd, MMM dd yyyy}");
        }

        // Day of week
        Console.WriteLine($"\nToday is: {DateTime.Today.DayOfWeek}");
        Console.WriteLine($"Is weekend: {DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday}");
    }
}
