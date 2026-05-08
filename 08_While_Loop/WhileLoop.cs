using System;

class WhileLoop
{
    static void Main()
    {
        // Countdown
        Console.WriteLine("Countdown from 10:");
        int count = 10;
        while (count >= 0)
        {
            Console.Write($"{count} ");
            count--;
        }

        // Guess the number game
        Console.WriteLine("\n\n--- Guess the Number Game ---");
        int secret = 42;
        int guess = 0;
        int attempts = 0;

        while (guess != secret)
        {
            Console.Write("Guess the number (1-100): ");
            guess = int.Parse(Console.ReadLine());
            attempts++;

            if (guess < secret)
                Console.WriteLine("Too low!");
            else if (guess > secret)
                Console.WriteLine("Too high!");
            else
                Console.WriteLine($"Correct! You got it in {attempts} attempts.");
        }
    }
}
