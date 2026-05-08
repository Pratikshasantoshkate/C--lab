using System;

class VariablesAndDataTypes
{
    static void Main()
    {
        int age = 25;
        double salary = 55000.75;
        char grade = 'A';
        string name = "Alice";
        bool isEmployed = true;
        float temperature = 36.6f;
        long population = 7800000000L;
        decimal price = 199.99m;

        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Salary: {salary}");
        Console.WriteLine($"Grade: {grade}");
        Console.WriteLine($"Employed: {isEmployed}");
        Console.WriteLine($"Temperature: {temperature}");
        Console.WriteLine($"Population: {population}");
        Console.WriteLine($"Price: {price}");
    }
}
