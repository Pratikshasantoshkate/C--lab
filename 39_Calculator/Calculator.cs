using System;
using System.Collections.Generic;

class Calculator
{
    private double memory = 0;
    private List<string> history = new List<string>();

    public double Add(double a, double b) => Record(a, "+", b, a + b);
    public double Subtract(double a, double b) => Record(a, "-", b, a - b);
    public double Multiply(double a, double b) => Record(a, "*", b, a * b);
    public double Divide(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
        return Record(a, "/", b, a / b);
    }
    public double Power(double a, double b) => Record(a, "^", b, Math.Pow(a, b));
    public double Modulo(double a, double b) => Record(a, "%", b, a % b);

    public double Sqrt(double a)
    {
        if (a < 0) throw new ArgumentException("Cannot take sqrt of negative number.");
        double result = Math.Sqrt(a);
        history.Add($"sqrt({a}) = {result}");
        return result;
    }

    private double Record(double a, string op, double b, double result)
    {
        history.Add($"{a} {op} {b} = {result}");
        return result;
    }

    public void StoreMemory(double value) => memory = value;
    public double RecallMemory() => memory;
    public void ClearMemory() => memory = 0;

    public void PrintHistory()
    {
        Console.WriteLine("\n--- Calculation History ---");
        if (history.Count == 0) { Console.WriteLine("No history."); return; }
        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"  {i + 1}. {history[i]}");
    }

    static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("=== Calculator Demo ===");
        Console.WriteLine($"10 + 5 = {calc.Add(10, 5)}");
        Console.WriteLine($"10 - 3 = {calc.Subtract(10, 3)}");
        Console.WriteLine($"4 * 7  = {calc.Multiply(4, 7)}");
        Console.WriteLine($"20 / 4 = {calc.Divide(20, 4)}");
        Console.WriteLine($"2 ^ 8  = {calc.Power(2, 8)}");
        Console.WriteLine($"17 % 5 = {calc.Modulo(17, 5)}");
        Console.WriteLine($"sqrt(144) = {calc.Sqrt(144)}");

        // Memory
        calc.StoreMemory(calc.Add(100, 200));
        Console.WriteLine($"\nMemory stored: {calc.RecallMemory()}");

        calc.PrintHistory();

        // Error handling
        try { calc.Divide(5, 0); }
        catch (DivideByZeroException ex) { Console.WriteLine($"\nError: {ex.Message}"); }
    }
}
