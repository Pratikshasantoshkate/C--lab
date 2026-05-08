using System;

class DoWhileLoop
{
    static void Main()
    {
        // Menu-driven program using do-while
        int choice;
        do
        {
            Console.WriteLine("\n--- Simple Calculator Menu ---");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("0. Exit");
            Console.Write("Enter choice: ");
            choice = int.Parse(Console.ReadLine());

            if (choice >= 1 && choice <= 4)
            {
                Console.Write("Enter first number: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Enter second number: ");
                double b = double.Parse(Console.ReadLine());

                double result = choice switch
                {
                    1 => a + b,
                    2 => a - b,
                    3 => a * b,
                    4 => b != 0 ? a / b : double.NaN,
                    _ => 0
                };

                if (choice == 4 && b == 0)
                    Console.WriteLine("Cannot divide by zero!");
                else
                    Console.WriteLine($"Result: {result}");
            }
        } while (choice != 0);

        Console.WriteLine("Goodbye!");
    }
}
