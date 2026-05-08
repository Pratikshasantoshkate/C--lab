using System;
using System.Text.RegularExpressions;

class PalindromeChecker
{
    // Simple string palindrome
    static bool IsPalindrome(string s)
    {
        s = s.ToLower();
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            if (s[left] != s[right]) return false;
            left++; right--;
        }
        return true;
    }

    // Ignore spaces and punctuation
    static bool IsPalindromePhrase(string s)
    {
        string cleaned = Regex.Replace(s.ToLower(), @"[^a-z0-9]", "");
        return IsPalindrome(cleaned);
    }

    // Number palindrome
    static bool IsNumberPalindrome(int n)
    {
        if (n < 0) return false;
        int original = n, reversed = 0;
        while (n > 0)
        {
            reversed = reversed * 10 + n % 10;
            n /= 10;
        }
        return original == reversed;
    }

    // Find all palindromic substrings
    static void FindPalindromicSubstrings(string s)
    {
        Console.WriteLine($"\nPalindromic substrings in '{s}':");
        for (int i = 0; i < s.Length; i++)
            for (int j = i + 2; j <= s.Length; j++)
            {
                string sub = s[i..j];
                if (IsPalindrome(sub))
                    Console.WriteLine($"  '{sub}' at [{i},{j - 1}]");
            }
    }

    static void Main()
    {
        // String palindromes
        string[] words = { "racecar", "hello", "level", "madam", "world", "noon", "civic" };
        Console.WriteLine("String Palindromes:");
        foreach (string w in words)
            Console.WriteLine($"  '{w}': {(IsPalindrome(w) ? "Palindrome" : "Not palindrome")}");

        // Phrase palindromes
        string[] phrases = {
            "A man a plan a canal Panama",
            "Was it a car or a cat I saw",
            "Hello World",
            "Never odd or even"
        };
        Console.WriteLine("\nPhrase Palindromes (ignoring spaces/punctuation):");
        foreach (string p in phrases)
            Console.WriteLine($"  '{p}': {(IsPalindromePhrase(p) ? "Palindrome" : "Not palindrome")}");

        // Number palindromes
        int[] numbers = { 121, 123, 1221, 12321, -121, 0 };
        Console.WriteLine("\nNumber Palindromes:");
        foreach (int n in numbers)
            Console.WriteLine($"  {n}: {(IsNumberPalindrome(n) ? "Palindrome" : "Not palindrome")}");

        FindPalindromicSubstrings("abacaba");
    }
}
