using System;

class SwitchStatement
{
    static void Main()
    {
        Console.Write("Enter day number (1-7): ");
        int day = int.Parse(Console.ReadLine());

        string dayName = day switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            6 => "Saturday",
            7 => "Sunday",
            _ => "Invalid day"
        };

        Console.WriteLine($"Day: {dayName}");

        // Classic switch
        Console.Write("\nEnter a season (1=Spring, 2=Summer, 3=Autumn, 4=Winter): ");
        int season = int.Parse(Console.ReadLine());

        switch (season)
        {
            case 1:
                Console.WriteLine("Spring - Flowers bloom!");
                break;
            case 2:
                Console.WriteLine("Summer - It's hot!");
                break;
            case 3:
                Console.WriteLine("Autumn - Leaves fall!");
                break;
            case 4:
                Console.WriteLine("Winter - It's cold!");
                break;
            default:
                Console.WriteLine("Unknown season.");
                break;
        }
    }
}
