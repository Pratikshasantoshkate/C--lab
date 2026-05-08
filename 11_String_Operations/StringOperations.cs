using System;

class StringOperations
{
    static void Main()
    {
        string text = "  Hello, C# World!  ";

        Console.WriteLine($"Original       : '{text}'");
        Console.WriteLine($"Trimmed        : '{text.Trim()}'");
        Console.WriteLine($"Upper          : '{text.Trim().ToUpper()}'");
        Console.WriteLine($"Lower          : '{text.Trim().ToLower()}'");
        Console.WriteLine($"Length         : {text.Trim().Length}");
        Console.WriteLine($"Replace        : '{text.Trim().Replace("World", "Universe")}'");
        Console.WriteLine($"Contains 'C#'  : {text.Contains("C#")}");
        Console.WriteLine($"Starts w 'Hello': {text.Trim().StartsWith("Hello")}");
        Console.WriteLine($"Index of 'C#'  : {text.IndexOf("C#")}");
        Console.WriteLine($"Substring(7,2) : '{text.Trim().Substring(7, 2)}'");

        // String split
        string csv = "Alice,Bob,Charlie,Diana";
        string[] names = csv.Split(',');
        Console.WriteLine("\nSplit CSV:");
        foreach (string name in names)
            Console.WriteLine($"  - {name}");

        // String join
        string joined = string.Join(" | ", names);
        Console.WriteLine($"\nJoined: {joined}");

        // Check palindrome
        string word = "racecar";
        char[] chars = word.ToCharArray();
        Array.Reverse(chars);
        string reversed = new string(chars);
        Console.WriteLine($"\n'{word}' is palindrome: {word == reversed}");
    }
}
