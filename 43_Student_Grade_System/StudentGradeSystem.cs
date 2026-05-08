using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public int RollNumber { get; set; }
    public Dictionary<string, double> Marks { get; set; } = new Dictionary<string, double>();

    public Student(string name, int roll) { Name = name; RollNumber = roll; }

    public void AddMark(string subject, double mark) => Marks[subject] = mark;

    public double Average => Marks.Count > 0 ? Marks.Values.Average() : 0;
    public double Total => Marks.Values.Sum();
    public double Highest => Marks.Count > 0 ? Marks.Values.Max() : 0;
    public double Lowest => Marks.Count > 0 ? Marks.Values.Min() : 0;

    public string Grade => Average switch
    {
        >= 90 => "A+",
        >= 80 => "A",
        >= 70 => "B",
        >= 60 => "C",
        >= 50 => "D",
        _     => "F"
    };

    public bool IsPassed => Marks.Values.All(m => m >= 40);

    public void PrintReport()
    {
        Console.WriteLine($"\n{'=',40}");
        Console.WriteLine($"  Student: {Name} (Roll: {RollNumber})");
        Console.WriteLine($"{'=',40}");
        foreach (var kvp in Marks)
            Console.WriteLine($"  {kvp.Key,-15}: {kvp.Value,6:F1}");
        Console.WriteLine($"  {new string('-', 25)}");
        Console.WriteLine($"  Total          : {Total:F1}");
        Console.WriteLine($"  Average        : {Average:F2}");
        Console.WriteLine($"  Grade          : {Grade}");
        Console.WriteLine($"  Status         : {(IsPassed ? "PASS" : "FAIL")}");
    }
}

class StudentGradeSystem
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student("Alice", 101),
            new Student("Bob", 102),
            new Student("Charlie", 103)
        };

        string[] subjects = { "Math", "Science", "English", "History", "CS" };
        double[][] marks = {
            new[] { 92.0, 88.0, 95.0, 78.0, 97.0 },
            new[] { 75.0, 82.0, 68.0, 90.0, 85.0 },
            new[] { 55.0, 60.0, 72.0, 38.0, 65.0 }
        };

        for (int i = 0; i < students.Count; i++)
            for (int j = 0; j < subjects.Length; j++)
                students[i].AddMark(subjects[j], marks[i][j]);

        foreach (Student s in students) s.PrintReport();

        Console.WriteLine("\n--- Class Summary ---");
        Console.WriteLine($"Class Average: {students.Average(s => s.Average):F2}");
        Console.WriteLine($"Top Student: {students.OrderByDescending(s => s.Average).First().Name}");
        Console.WriteLine($"Pass Rate: {students.Count(s => s.IsPassed)}/{students.Count}");
    }
}
