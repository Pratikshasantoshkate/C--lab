using System;

class ArithmeticOperations
{
    static void Main()
    {
        int a = 20, b = 6;

        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"Addition:       {a} + {b} = {a + b}");
        Console.WriteLine($"Subtraction:    {a} - {b} = {a - b}");
        Console.WriteLine($"Multiplication: {a} * {b} = {a * b}");
        Console.WriteLine($"Division:       {a} / {b} = {a / b}");
        Console.WriteLine($"Modulus:        {a} % {b} = {a % b}");

        double x = 20.0, y = 6.0;
        Console.WriteLine($"\nDouble Division: {x} / {y} = {x / y:F4}");
        Console.WriteLine($"Power: Math.Pow({a}, 3) = {Math.Pow(a, 3)}");
        Console.WriteLine($"Square Root: Math.Sqrt({a}) = {Math.Sqrt(a):F4}");
    }
}
