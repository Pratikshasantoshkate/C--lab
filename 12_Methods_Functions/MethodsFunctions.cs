using System;

class MethodsFunctions
{
    // Method with return value
    static int Add(int a, int b) => a + b;

    // Method with multiple parameters
    static double CalculateArea(double length, double width) => length * width;

    // Void method
    static void PrintSeparator(char ch = '-', int count = 30)
    {
        Console.WriteLine(new string(ch, count));
    }

    // Method with out parameter
    static void MinMax(int[] arr, out int min, out int max)
    {
        min = max = arr[0];
        foreach (int n in arr)
        {
            if (n < min) min = n;
            if (n > max) max = n;
        }
    }

    // Recursive method
    static int Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

    // Method overloading
    static double Multiply(double a, double b) => a * b;
    static int Multiply(int a, int b) => a * b;
    static string Multiply(string s, int times) => string.Concat(Enumerable.Repeat(s, times));

    static void Main()
    {
        PrintSeparator('=');
        Console.WriteLine("Method Demonstrations");
        PrintSeparator('=');

        Console.WriteLine($"Add(5, 3) = {Add(5, 3)}");
        Console.WriteLine($"Area(4.5, 3.2) = {CalculateArea(4.5, 3.2):F2}");
        Console.WriteLine($"Factorial(6) = {Factorial(6)}");

        int[] nums = { 4, 1, 9, 3, 7 };
        MinMax(nums, out int min, out int max);
        Console.WriteLine($"Min={min}, Max={max}");

        Console.WriteLine($"Multiply(3, 4) = {Multiply(3, 4)}");
        Console.WriteLine($"Multiply(2.5, 4.0) = {Multiply(2.5, 4.0)}");
        Console.WriteLine($"Multiply(\"Ha\", 3) = {Multiply("Ha", 3)}");
    }
}
