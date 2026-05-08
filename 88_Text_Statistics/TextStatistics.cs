using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

class TextStatistics
{
    static string[] Tokenize(string text)
        => Regex.Split(text.ToLower(), @"[^a-z']+")
                .Where(w => w.Length > 0)
                .ToArray();

    static Dictionary<string, int> WordFrequency(string[] words)
    {
        var freq = new Dictionary<string, int>();
        foreach (string w in words)
            freq[w] = freq.GetValueOrDefault(w, 0) + 1;
        return freq;
    }

    static double ReadabilityScore(string text)
    {
        // Flesch Reading Ease (simplified)
        string[] sentences = Regex.Split(text, @"[.!?]+").Where(s => s.Trim().Length > 0).ToArray();
        string[] words = Tokenize(text);
        int syllables = words.Sum(CountSyllables);

        if (sentences.Length == 0 || words.Length == 0) return 0;

        double asl = (double)words.Length / sentences.Length;
        double asw = (double)syllables / words.Length;
        return 206.835 - 1.015 * asl - 84.6 * asw;
    }

    static int CountSyllables(string word)
    {
        word = word.ToLower();
        int count = 0;
        bool prevVowel = false;
        string vowels = "aeiouy";
        foreach (char c in word)
        {
            bool isVowel = vowels.Contains(c);
            if (isVowel && !prevVowel) count++;
            prevVowel = isVowel;
        }
        if (word.EndsWith("e") && count > 1) count--;
        return Math.Max(1, count);
    }

    static Dictionary<char, int> CharFrequency(string text)
    {
        var freq = new Dictionary<char, int>();
        foreach (char c in text.ToLower())
            if (char.IsLetter(c))
                freq[c] = freq.GetValueOrDefault(c, 0) + 1;
        return freq;
    }

    static void Analyze(string text)
    {
        string[] words = Tokenize(text);
        string[] sentences = Regex.Split(text, @"[.!?]+").Where(s => s.Trim().Length > 0).ToArray();
        string[] lines = text.Split('\n');

        Console.WriteLine("=== Text Statistics ===\n");
        Console.WriteLine($"Characters (total):    {text.Length}");
        Console.WriteLine($"Characters (no spaces):{text.Replace(" ", "").Length}");
        Console.WriteLine($"Words:                 {words.Length}");
        Console.WriteLine($"Sentences:             {sentences.Length}");
        Console.WriteLine($"Lines:                 {lines.Length}");
        Console.WriteLine($"Paragraphs:            {text.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries).Length}");
        Console.WriteLine($"Avg word length:       {words.Average(w => w.Length):F2}");
        Console.WriteLine($"Avg sentence length:   {(double)words.Length / sentences.Length:F1} words");
        Console.WriteLine($"Readability score:     {readabilityScore(text):F1} (Flesch)");

        // Top 10 words
        var freq = WordFrequency(words);
        var stopWords = new HashSet<string> { "the", "a", "an", "is", "it", "in", "of", "to", "and", "or", "that", "this" };
        Console.WriteLine("\nTop 10 words (excluding stop words):");
        freq.Where(kv => !stopWords.Contains(kv.Key) && kv.Key.Length > 2)
            .OrderByDescending(kv => kv.Value)
            .Take(10)
            .ToList()
            .ForEach(kv => Console.WriteLine($"  '{kv.Key}': {kv.Value}x"));

        // Unique words
        Console.WriteLine($"\nUnique words: {freq.Count}");
        Console.WriteLine($"Lexical diversity: {(double)freq.Count / words.Length:P1}");

        // Longest words
        Console.WriteLine("\nTop 5 longest words:");
        words.Distinct().OrderByDescending(w => w.Length).Take(5)
             .ToList().ForEach(w => Console.WriteLine($"  '{w}' ({w.Length} chars)"));

        // Character frequency (top 5)
        Console.WriteLine("\nTop 5 most frequent letters:");
        CharFrequency(text).OrderByDescending(kv => kv.Value).Take(5)
            .ToList().ForEach(kv => Console.WriteLine($"  '{kv.Key}': {kv.Value}x"));
    }

    static double readabilityScore(string text) => ReadabilityScore(text);

    static void Main()
    {
        string sampleText = @"C# is a modern, object-oriented programming language developed by Microsoft. 
It is designed for building a wide range of applications that run on the .NET framework. 
C# combines the power of C++ with the simplicity of Visual Basic. 
The language supports strong typing, lexical scoping, imperative, declarative, functional, 
generic, object-oriented, and component-oriented programming disciplines. 
C# was designed by Anders Hejlsberg and his team during the development of the .NET framework. 
It has evolved significantly over the years, with each version introducing powerful new features. 
Modern C# supports pattern matching, records, nullable reference types, and asynchronous programming.";

        Analyze(sampleText);
    }
}
