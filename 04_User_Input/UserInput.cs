using System;

class UserInput
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter your height in meters: ");
        double height = double.Parse(Console.ReadLine());

        Console.WriteLine("\n--- Your Details ---");
        Console.WriteLine($"Name   : {name}");
        Console.WriteLine($"Age    : {age}");
        Console.WriteLine($"Height : {height} m");
    }
}
