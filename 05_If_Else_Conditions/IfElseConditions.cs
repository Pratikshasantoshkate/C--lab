using System;

class IfElseConditions
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());

        if (number > 0)
            Console.WriteLine($"{number} is Positive.");
        else if (number < 0)
            Console.WriteLine($"{number} is Negative.");
        else
            Console.WriteLine("The number is Zero.");

        // Grade checker
        Console.Write("\nEnter your score (0-100): ");
        int score = int.Parse(Console.ReadLine());

        string grade;
        if (score >= 90)
            grade = "A";
        else if (score >= 80)
            grade = "B";
        else if (score >= 70)
            grade = "C";
        else if (score >= 60)
            grade = "D";
        else
            grade = "F";

        Console.WriteLine($"Your grade is: {grade}");
    }
}
