using System;

class NumberPatterns
{
    static void PrintPattern(string title, Action print)
    {
        Console.WriteLine($"\n--- {title} ---");
        print();
    }

    static void Main()
    {
        int n = 5;

        // Right triangle
        PrintPattern("Right Triangle", () =>
        {
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++) Console.Write(j + " ");
                Console.WriteLine();
            }
        });

        // Inverted triangle
        PrintPattern("Inverted Triangle", () =>
        {
            for (int i = n; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++) Console.Write("* ");
                Console.WriteLine();
            }
        });

        // Pyramid
        PrintPattern("Pyramid", () =>
        {
            for (int i = 1; i <= n; i++)
            {
                Console.Write(new string(' ', n - i));
                for (int j = 1; j <= 2 * i - 1; j++) Console.Write("*");
                Console.WriteLine();
            }
        });

        // Diamond
        PrintPattern("Diamond", () =>
        {
            for (int i = 1; i <= n; i++)
            {
                Console.Write(new string(' ', n - i));
                Console.WriteLine(new string('*', 2 * i - 1));
            }
            for (int i = n - 1; i >= 1; i--)
            {
                Console.Write(new string(' ', n - i));
                Console.WriteLine(new string('*', 2 * i - 1));
            }
        });

        // Pascal's Triangle
        PrintPattern("Pascal's Triangle", () =>
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write(new string(' ', n - i));
                long val = 1;
                for (int j = 0; j <= i; j++)
                {
                    Console.Write($"{val} ");
                    val = val * (i - j) / (j + 1);
                }
                Console.WriteLine();
            }
        });

        // Number spiral (Floyd's triangle)
        PrintPattern("Floyd's Triangle", () =>
        {
            int num = 1;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++) Console.Write($"{num++} ");
                Console.WriteLine();
            }
        });
    }
}
