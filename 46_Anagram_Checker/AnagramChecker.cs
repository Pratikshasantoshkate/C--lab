using System;
using System.Collections.Generic;
using System.Linq;

class AnagramChecker
{
    // Method 1: Sort and compare
    static bool IsAnagramSort(string a, string b)
    {
        a = a.ToLower().Replace(" ", "");
        b = b.ToLower().Replace(" ", "");
        if (a.Length != b.Length) return false;
        char[] ca = a.ToCharArray();
        char[] cb = b.ToCharArray();
        Array.Sort(ca);
        Array.Sort(cb);
        return new string(ca) == new string(cb);
    }

    // Method 2: Character frequency
    static bool IsAnagramFreq(string a, string b)
    {
        a = a.ToLower().Replace(" ", "");
        b = b.ToLower().Replace(" ", "");
        if (a.Length != b.Length) return false;

        int[] freq = new int[26];
        foreach (char c in a) freq[c - 'a']++;
        foreach (char c in b) freq[c - 'a']--;
        return freq.All(f => f == 0);
    }

    // Group anagrams from a list
    static Dictionary<string, List<string>> GroupAnagrams(string[] words)
    {
        var groups = new Dictionary<string, List<string>>();
        foreach (string word in words)
        {
            char[] chars = word.ToLower().ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);

            if (!groups.ContainsKey(key))
                groups[key] = new List<string>();
            groups[key].Add(word);
        }
        return groups;
    }

    static void Main()
    {
        // Pair checks
        var pairs = new (string, string)[]
        {
            ("listen", "silent"),
            ("hello", "world"),
            ("triangle", "integral"),
            ("Astronomer", "Moon starer"),
            ("abc", "cab")
        };

        Console.WriteLine("Anagram Checks:");
        foreach (var (a, b) in pairs)
        {
            bool result = IsAnagramFreq(a, b);
            Console.WriteLine($"  '{a}' & '{b}': {(result ? "Anagram" : "Not anagram")}");
        }

        // Group anagrams
        string[] words = { "eat", "tea", "tan", "ate", "nat", "bat", "tab", "arc", "car", "rac" };
        Console.WriteLine("\nGrouped Anagrams:");
        var groups = GroupAnagrams(words);
        int groupNum = 1;
        foreach (var group in groups.Values)
        {
            Console.WriteLine($"  Group {groupNum++}: [{string.Join(", ", group)}]");
        }
    }
}
