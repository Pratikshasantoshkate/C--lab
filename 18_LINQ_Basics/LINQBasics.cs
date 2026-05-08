using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }
    public string Major { get; set; }
}

class LINQBasics
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Alice",   Age = 20, GPA = 3.8, Major = "CS" },
            new Student { Name = "Bob",     Age = 22, GPA = 3.2, Major = "Math" },
            new Student { Name = "Charlie", Age = 21, GPA = 3.9, Major = "CS" },
            new Student { Name = "Diana",   Age = 19, GPA = 3.5, Major = "Physics" },
            new Student { Name = "Eve",     Age = 23, GPA = 2.9, Major = "Math" },
            new Student { Name = "Frank",   Age = 20, GPA = 3.7, Major = "CS" }
        };

        // Filter
        Console.WriteLine("CS Students with GPA > 3.5:");
        var csStudents = students.Where(s => s.Major == "CS" && s.GPA > 3.5)
                                 .OrderByDescending(s => s.GPA);
        foreach (var s in csStudents)
            Console.WriteLine($"  {s.Name} - GPA: {s.GPA}");

        // Select / Projection
        Console.WriteLine("\nAll student names (uppercase):");
        var names = students.Select(s => s.Name.ToUpper());
        Console.WriteLine(string.Join(", ", names));

        // Aggregates
        Console.WriteLine($"\nAverage GPA: {students.Average(s => s.GPA):F2}");
        Console.WriteLine($"Highest GPA: {students.Max(s => s.GPA)}");
        Console.WriteLine($"Youngest: {students.Min(s => s.Age)}");

        // GroupBy
        Console.WriteLine("\nStudents by Major:");
        var grouped = students.GroupBy(s => s.Major);
        foreach (var group in grouped)
        {
            Console.WriteLine($"  {group.Key}:");
            foreach (var s in group)
                Console.WriteLine($"    - {s.Name} (GPA: {s.GPA})");
        }

        // First, Any, All, Count
        Console.WriteLine($"\nAny student with GPA > 3.8? {students.Any(s => s.GPA > 3.8)}");
        Console.WriteLine($"All students GPA > 2.5? {students.All(s => s.GPA > 2.5)}");
        Console.WriteLine($"Count of Math students: {students.Count(s => s.Major == "Math")}");
        Console.WriteLine($"Top student: {students.OrderByDescending(s => s.GPA).First().Name}");
    }
}
