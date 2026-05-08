using System;
using System.Collections.Generic;
using System.Text;

class CompressionRLE
{
    // Run-Length Encoding
    static string Encode(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        StringBuilder sb = new StringBuilder();
        int count = 1;

        for (int i = 1; i <= input.Length; i++)
        {
            if (i < input.Length && input[i] == input[i - 1])
            {
                count++;
            }
            else
            {
                sb.Append(count > 1 ? $"{count}{input[i - 1]}" : $"{input[i - 1]}");
                count = 1;
            }
        }
        return sb.ToString();
    }

    static string Decode(string encoded)
    {
        if (string.IsNullOrEmpty(encoded)) return encoded;

        StringBuilder sb = new StringBuilder();
        int i = 0;

        while (i < encoded.Length)
        {
            string numStr = "";
            while (i < encoded.Length && char.IsDigit(encoded[i]))
                numStr += encoded[i++];

            if (i < encoded.Length)
            {
                int count = numStr.Length > 0 ? int.Parse(numStr) : 1;
                sb.Append(new string(encoded[i++], count));
            }
        }
        return sb.ToString();
    }

    // Huffman-like frequency analysis
    static Dictionary<char, int> GetFrequency(string text)
    {
        var freq = new Dictionary<char, int>();
        foreach (char c in text)
            freq[c] = freq.GetValueOrDefault(c, 0) + 1;
        return freq;
    }

    // Simple dictionary compression
    static (string compressed, Dictionary<string, string> dict) DictionaryCompress(string text)
    {
        string[] words = text.Split(' ');
        var freq = new Dictionary<string, int>();
        foreach (string w in words)
            freq[w] = freq.GetValueOrDefault(w, 0) + 1;

        // Build dictionary for repeated words
        var dict = new Dictionary<string, string>();
        int code = 0;
        foreach (var kv in freq.Where(kv => kv.Value > 1).OrderByDescending(kv => kv.Value))
            dict[kv.Key] = $"#{code++}";

        // Compress
        StringBuilder sb = new StringBuilder();
        foreach (string w in words)
            sb.Append((dict.ContainsKey(w) ? dict[w] : w) + " ");

        return (sb.ToString().Trim(), dict);
    }

    static double CompressionRatio(string original, string compressed) =>
        (1.0 - (double)compressed.Length / original.Length) * 100;

    static void Main()
    {
        Console.WriteLine("=== Run-Length Encoding (RLE) ===\n");

        string[] testStrings = {
            "AAABBBCCDDDDEEEE",
            "AABBAABB",
            "ABCDEF",
            "AAAAAAAAAA",
            "AABBCCDDEE"
        };

        foreach (string s in testStrings)
        {
            string encoded = Encode(s);
            string decoded = Decode(encoded);
            double ratio = CompressionRatio(s, encoded);
            Console.WriteLine($"  Original: '{s}' ({s.Length} chars)");
            Console.WriteLine($"  Encoded:  '{encoded}' ({encoded.Length} chars)");
            Console.WriteLine($"  Decoded:  '{decoded}'");
            Console.WriteLine($"  Ratio:    {ratio:F1}% {(ratio > 0 ? "compression" : "expansion")}");
            Console.WriteLine($"  Match:    {s == decoded}");
            Console.WriteLine();
        }

        // Frequency analysis
        Console.WriteLine("=== Character Frequency Analysis ===");
        string text = "hello world";
        var freq = GetFrequency(text);
        Console.WriteLine($"Text: '{text}'");
        Console.WriteLine("Frequencies:");
        freq.OrderByDescending(kv => kv.Value)
            .ToList()
            .ForEach(kv => Console.WriteLine($"  '{(kv.Key == ' ' ? "SPACE" : kv.Key.ToString())}': {kv.Value}x  {'█',0}{new string('█', kv.Value)}"));

        // Dictionary compression
        Console.WriteLine("\n=== Dictionary Compression ===");
        string longText = "the quick brown fox jumps over the lazy dog the fox was quick";
        var (compressed, dict) = DictionaryCompress(longText);
        Console.WriteLine($"Original:   '{longText}' ({longText.Length} chars)");
        Console.WriteLine($"Compressed: '{compressed}' ({compressed.Length} chars)");
        Console.WriteLine($"Dictionary: {string.Join(", ", dict.Select(kv => $"'{kv.Key}'->{kv.Value}"))}");
        Console.WriteLine($"Ratio: {CompressionRatio(longText, compressed):F1}%");
    }
}
