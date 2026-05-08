using System;
using System.IO;
using System.Collections.Generic;

class FileIO
{
    static void Main()
    {
        string filePath = "sample.txt";

        // Write to file
        Console.WriteLine("Writing to file...");
        string[] lines = {
            "Line 1: Hello, File I/O!",
            "Line 2: C# makes file handling easy.",
            "Line 3: Reading and writing files.",
            "Line 4: This is the last line."
        };
        File.WriteAllLines(filePath, lines);
        Console.WriteLine($"Written {lines.Length} lines to '{filePath}'");

        // Read all text
        Console.WriteLine("\nReading entire file:");
        string content = File.ReadAllText(filePath);
        Console.WriteLine(content);

        // Read line by line
        Console.WriteLine("Reading line by line:");
        string[] readLines = File.ReadAllLines(filePath);
        for (int i = 0; i < readLines.Length; i++)
            Console.WriteLine($"  [{i + 1}] {readLines[i]}");

        // Append to file
        File.AppendAllText(filePath, "\nLine 5: Appended line.");
        Console.WriteLine("\nAfter appending:");
        Console.WriteLine(File.ReadAllText(filePath));

        // File info
        FileInfo info = new FileInfo(filePath);
        Console.WriteLine($"\nFile Info:");
        Console.WriteLine($"  Name: {info.Name}");
        Console.WriteLine($"  Size: {info.Length} bytes");
        Console.WriteLine($"  Created: {info.CreationTime}");

        // Cleanup
        File.Delete(filePath);
        Console.WriteLine($"\nFile '{filePath}' deleted.");
    }
}
