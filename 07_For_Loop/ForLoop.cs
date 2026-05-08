using System;

class ForLoop
{
    static void Main()
    {
        // Basic for loop
        Console.WriteLine("Numbers 1 to 10:");
        for (int i = 1; i <= 10; i++)
            Console.Write($"{i} ");

        // Multiplication table
        Console.Write("\n\nEnter a number for multiplication table: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nMultiplication Table of {n}:");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{n} x {i} = {n * i}");

        // Sum of first N natural numbers
        Console.Write("\nEnter N to find sum of first N natural numbers: ");
        int limit = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= limit; i++)
            sum += i;

        Console.WriteLine($"Sum of first {limit} natural numbers = {sum}");
    }
}
