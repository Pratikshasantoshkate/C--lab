using System;

class NumberGuessingGame
{
    static void PlayGame(int minVal, int maxVal, int maxAttempts)
    {
        Random rng = new Random();
        int secret = rng.Next(minVal, maxVal + 1);
        int attempts = 0;
        bool won = false;

        Console.WriteLine($"\nGuess the number between {minVal} and {maxVal}.");
        Console.WriteLine($"You have {maxAttempts} attempts.\n");

        while (attempts < maxAttempts)
        {
            Console.Write($"Attempt {attempts + 1}/{maxAttempts}: ");
            if (!int.TryParse(Console.ReadLine(), out int guess))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            attempts++;

            if (guess == secret)
            {
                won = true;
                break;
            }

            int diff = Math.Abs(secret - guess);
            string hint = diff <= 5 ? "Very close!" : diff <= 15 ? "Close!" : "Far away.";

            if (guess < secret)
                Console.WriteLine($"Too low! {hint} ({maxAttempts - attempts} attempts left)");
            else
                Console.WriteLine($"Too high! {hint} ({maxAttempts - attempts} attempts left)");
        }

        if (won)
        {
            Console.WriteLine($"\nCongratulations! You guessed {secret} in {attempts} attempt(s)!");
            string rating = attempts == 1 ? "Perfect!" : attempts <= 3 ? "Excellent!" : attempts <= 6 ? "Good!" : "Keep practicing!";
            Console.WriteLine($"Rating: {rating}");
        }
        else
        {
            Console.WriteLine($"\nGame over! The number was {secret}.");
        }
    }

    static void Main()
    {
        Console.WriteLine("=== Number Guessing Game ===");

        bool playAgain = true;
        while (playAgain)
        {
            Console.WriteLine("\nSelect difficulty:");
            Console.WriteLine("1. Easy   (1-50,  10 attempts)");
            Console.WriteLine("2. Medium (1-100,  7 attempts)");
            Console.WriteLine("3. Hard   (1-500,  5 attempts)");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": PlayGame(1, 50, 10); break;
                case "2": PlayGame(1, 100, 7); break;
                case "3": PlayGame(1, 500, 5); break;
                default: Console.WriteLine("Invalid choice, playing Medium."); PlayGame(1, 100, 7); break;
            }

            Console.Write("\nPlay again? (y/n): ");
            playAgain = Console.ReadLine()?.ToLower() == "y";
        }

        Console.WriteLine("Thanks for playing!");
    }
}
