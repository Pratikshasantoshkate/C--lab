using System;
using System.Collections.Generic;
using System.Linq;

// The class under test
class MathUtils
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;
    public static double Divide(double a, double b)
    {
        if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
        return a / b;
    }
    public static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
            if (n % i == 0) return false;
        return true;
    }
    public static double Average(IEnumerable<double> values)
    {
        if (!values.Any()) throw new InvalidOperationException("Cannot average empty collection.");
        return values.Average();
    }
}

class StringUtils
{
    public static string Reverse(string s) => new string(s.Reverse().ToArray());
    public static bool IsPalindrome(string s) => s == Reverse(s);
    public static string TitleCase(string s) =>
        string.Join(" ", s.Split(' ').Select(w => char.ToUpper(w[0]) + w[1..].ToLower()));
}

// Simple test framework
class TestRunner
{
    private int passed = 0, failed = 0;
    private List<string> failures = new List<string>();

    public void Assert(string testName, bool condition)
    {
        if (condition)
        {
            Console.WriteLine($"  ✓ {testName}");
            passed++;
        }
        else
        {
            Console.WriteLine($"  ✗ {testName}");
            failures.Add(testName);
            failed++;
        }
    }

    public void AssertEqual<T>(string testName, T expected, T actual)
        => Assert(testName, EqualityComparer<T>.Default.Equals(expected, actual));

    public void AssertThrows<TException>(string testName, Action action) where TException : Exception
    {
        try
        {
            action();
            Console.WriteLine($"  ✗ {testName} (expected exception not thrown)");
            failed++;
        }
        catch (TException)
        {
            Console.WriteLine($"  ✓ {testName}");
            passed++;
        }
    }

    public void PrintSummary()
    {
        Console.WriteLine($"\n{'=',40}");
        Console.WriteLine($"Results: {passed} passed, {failed} failed");
        if (failures.Count > 0)
        {
            Console.WriteLine("Failed tests:");
            failures.ForEach(f => Console.WriteLine($"  - {f}"));
        }
    }
}

class UnitTestingDemo
{
    static void Main()
    {
        TestRunner runner = new TestRunner();

        // MathUtils tests
        Console.WriteLine("MathUtils Tests:");
        runner.AssertEqual("Add(2,3) = 5", 5, MathUtils.Add(2, 3));
        runner.AssertEqual("Add(-1,1) = 0", 0, MathUtils.Add(-1, 1));
        runner.AssertEqual("Subtract(10,4) = 6", 6, MathUtils.Subtract(10, 4));
        runner.AssertEqual("Divide(10,2) = 5", 5.0, MathUtils.Divide(10, 2));
        runner.AssertThrows<DivideByZeroException>("Divide by zero throws", () => MathUtils.Divide(5, 0));
        runner.Assert("IsPrime(7) = true", MathUtils.IsPrime(7));
        runner.Assert("IsPrime(1) = false", !MathUtils.IsPrime(1));
        runner.Assert("IsPrime(97) = true", MathUtils.IsPrime(97));
        runner.AssertEqual("Average([1,2,3]) = 2", 2.0, MathUtils.Average(new[] { 1.0, 2.0, 3.0 }));
        runner.AssertThrows<InvalidOperationException>("Average empty throws", () => MathUtils.Average(new double[0]));

        // StringUtils tests
        Console.WriteLine("\nStringUtils Tests:");
        runner.AssertEqual("Reverse('hello') = 'olleh'", "olleh", StringUtils.Reverse("hello"));
        runner.AssertEqual("Reverse('') = ''", "", StringUtils.Reverse(""));
        runner.Assert("IsPalindrome('racecar')", StringUtils.IsPalindrome("racecar"));
        runner.Assert("!IsPalindrome('hello')", !StringUtils.IsPalindrome("hello"));
        runner.AssertEqual("TitleCase", "Hello World", StringUtils.TitleCase("hello world"));

        runner.PrintSummary();
    }
}
