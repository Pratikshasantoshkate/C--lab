using System;

class CustomException : Exception
{
    public int ErrorCode { get; }

    public CustomException(string message, int errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }
}

class ExceptionHandling
{
    static int Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero!");
        return a / b;
    }

    static int ParseAndDouble(string input)
    {
        int value = int.Parse(input); // may throw FormatException
        if (value < 0)
            throw new CustomException("Negative numbers not allowed.", 1001);
        return value * 2;
    }

    static void Main()
    {
        // Basic try-catch-finally
        try
        {
            Console.WriteLine($"10 / 2 = {Divide(10, 2)}");
            Console.WriteLine($"10 / 0 = {Divide(10, 0)}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Division block finished.\n");
        }

        // Multiple catch blocks
        string[] inputs = { "5", "abc", "-3", "100" };
        foreach (string input in inputs)
        {
            try
            {
                int result = ParseAndDouble(input);
                Console.WriteLine($"ParseAndDouble(\"{input}\") = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine($"'{input}' is not a valid number.");
            }
            catch (CustomException ex)
            {
                Console.WriteLine($"Custom Error [{ex.ErrorCode}]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
