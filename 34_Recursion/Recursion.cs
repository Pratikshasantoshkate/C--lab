using System;
using System.Collections.Generic;

class Recursion
{
    // Factorial
    static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

    // Power
    static double Power(double base_, int exp)
    {
        if (exp == 0) return 1;
        if (exp < 0) return 1.0 / Power(base_, -exp);
        if (exp % 2 == 0)
        {
            double half = Power(base_, exp / 2);
            return half * half;
        }
        return base_ * Power(base_, exp - 1);
    }

    // GCD (Euclidean algorithm)
    static int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

    // Sum of digits
    static int SumOfDigits(int n)
    {
        if (n < 0) n = -n;
        if (n < 10) return n;
        return n % 10 + SumOfDigits(n / 10);
    }

    // Reverse string
    static string Reverse(string s)
    {
        if (s.Length <= 1) return s;
        return Reverse(s[1..]) + s[0];
    }

    // Tower of Hanoi
    static void Hanoi(int n, string from, string to, string aux)
    {
        if (n == 1)
        {
            Console.WriteLine($"  Move disk 1 from {from} to {to}");
            return;
        }
        Hanoi(n - 1, from, aux, to);
        Console.WriteLine($"  Move disk {n} from {from} to {to}");
        Hanoi(n - 1, aux, to, from);
    }

    // Flatten nested list
    static List<int> Flatten(object[] nested)
    {
        var result = new List<int>();
        foreach (var item in nested)
        {
            if (item is int i) result.Add(i);
            else if (item is object[] arr) result.AddRange(Flatten(arr));
        }
        return result;
    }

    static void Main()
    {
        Console.WriteLine("Factorials:");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"  {i}! = {Factorial(i)}");

        Console.WriteLine("\nPowers:");
        Console.WriteLine($"  2^10 = {Power(2, 10)}");
        Console.WriteLine($"  3^5  = {Power(3, 5)}");
        Console.WriteLine($"  2^-3 = {Power(2, -3)}");

        Console.WriteLine("\nGCD:");
        Console.WriteLine($"  GCD(48, 18) = {GCD(48, 18)}");
        Console.WriteLine($"  GCD(100, 75) = {GCD(100, 75)}");

        Console.WriteLine("\nSum of Digits:");
        Console.WriteLine($"  SumOfDigits(12345) = {SumOfDigits(12345)}");

        Console.WriteLine("\nReverse String:");
        Console.WriteLine($"  Reverse(\"Hello\") = {Reverse("Hello")}");

        Console.WriteLine("\nTower of Hanoi (3 disks):");
        Hanoi(3, "A", "C", "B");
    }
}
