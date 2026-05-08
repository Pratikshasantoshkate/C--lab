using System;
using System.Collections.Generic;
using System.Threading;

class MiniGameSnake
{
    const int Width = 20;
    const int Height = 10;

    enum Direction { Up, Down, Left, Right }

    static Queue<(int x, int y)> snake = new Queue<(int, int)>();
    static (int x, int y) head;
    static (int x, int y) food;
    static Direction dir = Direction.Right;
    static bool gameOver = false;
    static int score = 0;
    static Random rng = new Random();

    static void PlaceFood()
    {
        do { food = (rng.Next(1, Width - 1), rng.Next(1, Height - 1)); }
        while (snake.Contains(food));
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine($"Score: {score}  Length: {snake.Count}  (WASD to move, Q to quit)");

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (x == 0 || x == Width - 1 || y == 0 || y == Height - 1)
                    Console.Write('#');
                else if ((x, y) == head)
                    Console.Write('O');
                else if ((x, y) == food)
                    Console.Write('*');
                else if (snake.Contains((x, y)))
                    Console.Write('o');
                else
                    Console.Write(' ');
            }
            Console.WriteLine();
        }
    }

    static void Update()
    {
        (int dx, int dy) = dir switch
        {
            Direction.Up    => (0, -1),
            Direction.Down  => (0, 1),
            Direction.Left  => (-1, 0),
            Direction.Right => (1, 0),
            _               => (1, 0)
        };

        (int nx, int ny) = (head.x + dx, head.y + dy);

        // Wall collision
        if (nx <= 0 || nx >= Width - 1 || ny <= 0 || ny >= Height - 1)
        { gameOver = true; return; }

        // Self collision
        if (snake.Contains((nx, ny)))
        { gameOver = true; return; }

        snake.Enqueue(head);
        head = (nx, ny);

        if (head == food)
        {
            score += 10;
            PlaceFood();
        }
        else
        {
            snake.Dequeue();
        }
    }

    static void HandleInput()
    {
        if (!Console.KeyAvailable) return;
        ConsoleKey key = Console.ReadKey(true).Key;
        dir = key switch
        {
            ConsoleKey.W or ConsoleKey.UpArrow    when dir != Direction.Down  => Direction.Up,
            ConsoleKey.S or ConsoleKey.DownArrow  when dir != Direction.Up    => Direction.Down,
            ConsoleKey.A or ConsoleKey.LeftArrow  when dir != Direction.Right => Direction.Left,
            ConsoleKey.D or ConsoleKey.RightArrow when dir != Direction.Left  => Direction.Right,
            ConsoleKey.Q => throw new OperationCanceledException(),
            _ => dir
        };
    }

    static void Main()
    {
        Console.CursorVisible = false;
        Console.Clear();

        // Initialize snake
        head = (Width / 2, Height / 2);
        snake.Enqueue((head.x - 2, head.y));
        snake.Enqueue((head.x - 1, head.y));
        PlaceFood();

        Console.WriteLine("=== SNAKE GAME ===");
        Console.WriteLine("Controls: W/A/S/D or Arrow Keys | Q to quit");
        Console.WriteLine("Press any key to start...");
        Console.ReadKey(true);
        Console.Clear();

        try
        {
            while (!gameOver)
            {
                HandleInput();
                Update();
                Draw();
                Thread.Sleep(150);
            }
        }
        catch (OperationCanceledException)
        {
            Console.Clear();
            Console.WriteLine("Game quit by player.");
        }

        Console.CursorVisible = true;
        Console.Clear();
        Console.WriteLine("=== GAME OVER ===");
        Console.WriteLine($"Final Score: {score}");
        Console.WriteLine($"Snake Length: {snake.Count + 1}");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(true);
    }
}
