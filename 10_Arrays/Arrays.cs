using System;

class Arrays
{
    static void Main()
    {
        // Integer array
        int[] numbers = { 5, 3, 8, 1, 9, 2, 7, 4, 6 };

        Console.WriteLine("Original Array:");
        foreach (int n in numbers)
            Console.Write($"{n} ");

        // Find max and min
        int max = numbers[0], min = numbers[0];
        int sum = 0;
        foreach (int n in numbers)
        {
            if (n > max) max = n;
            if (n < min) min = n;
            sum += n;
        }

        Console.WriteLine($"\nMax: {max}");
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {(double)sum / numbers.Length:F2}");

        // Sort array
        Array.Sort(numbers);
        Console.WriteLine("\nSorted Array:");
        foreach (int n in numbers)
            Console.Write($"{n} ");

        // 2D Array
        Console.WriteLine("\n\n--- 2D Array (3x3 Matrix) ---");
        int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
                Console.Write($"{matrix[i, j]} ");
            Console.WriteLine();
        }
    }
}
