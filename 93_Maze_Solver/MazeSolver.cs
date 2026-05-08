using System;
using System.Collections.Generic;

class MazeSolver
{
    static char[,] maze;
    static int rows, cols;

    static void PrintMaze(char[,] m, string title = "")
    {
        if (title.Length > 0) Console.WriteLine(title);
        for (int i = 0; i < rows; i++)
        {
            Console.Write("  ");
            for (int j = 0; j < cols; j++)
                Console.Write(m[i, j]);
            Console.WriteLine();
        }
    }

    // BFS - finds shortest path
    static List<(int r, int c)> BFSSolve(int startR, int startC, int endR, int endC)
    {
        bool[,] visited = new bool[rows, cols];
        (int r, int c)[,] parent = new (int, int)[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                parent[i, j] = (-1, -1);

        Queue<(int r, int c)> queue = new Queue<(int, int)>();
        queue.Enqueue((startR, startC));
        visited[startR, startC] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            if (r == endR && c == endC)
            {
                // Reconstruct path
                List<(int, int)> path = new List<(int, int)>();
                int cr = endR, cc = endC;
                while (cr != -1)
                {
                    path.Add((cr, cc));
                    var (pr, pc) = parent[cr, cc];
                    cr = pr; cc = pc;
                }
                path.Reverse();
                return path;
            }

            for (int d = 0; d < 4; d++)
            {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols
                    && !visited[nr, nc] && maze[nr, nc] != '#')
                {
                    visited[nr, nc] = true;
                    parent[nr, nc] = (r, c);
                    queue.Enqueue((nr, nc));
                }
            }
        }
        return null; // No path
    }

    // DFS - finds a path (not necessarily shortest)
    static List<(int r, int c)> DFSSolve(int startR, int startC, int endR, int endC)
    {
        bool[,] visited = new bool[rows, cols];
        List<(int, int)> path = new List<(int, int)>();

        bool DFS(int r, int c)
        {
            if (r < 0 || r >= rows || c < 0 || c >= cols) return false;
            if (maze[r, c] == '#' || visited[r, c]) return false;

            visited[r, c] = true;
            path.Add((r, c));

            if (r == endR && c == endC) return true;

            if (DFS(r - 1, c) || DFS(r + 1, c) || DFS(r, c - 1) || DFS(r, c + 1))
                return true;

            path.RemoveAt(path.Count - 1);
            return false;
        }

        return DFS(startR, startC, endR, endC) ? path : null;
    }

    static void Main()
    {
        string[] mazeData = {
            "##########",
            "#S.......#",
            "#.######.#",
            "#.#....#.#",
            "#.#.##.#.#",
            "#...#..#.#",
            "###.#..#.#",
            "#...#....#",
            "#.######.#",
            "#.......E#",
            "##########"
        };

        rows = mazeData.Length;
        cols = mazeData[0].Length;
        maze = new char[rows, cols];

        int startR = 0, startC = 0, endR = 0, endC = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                maze[i, j] = mazeData[i][j];
                if (maze[i, j] == 'S') { startR = i; startC = j; }
                if (maze[i, j] == 'E') { endR = i; endC = j; }
            }

        PrintMaze(maze, "Original Maze:");

        // BFS solution
        var bfsPath = BFSSolve(startR, startC, endR, endC);
        if (bfsPath != null)
        {
            char[,] bfsMaze = (char[,])maze.Clone();
            foreach (var (r, c) in bfsPath)
                if (bfsMaze[r, c] == '.') bfsMaze[r, c] = '·';
            Console.WriteLine($"\nBFS Solution (shortest path, {bfsPath.Count} steps):");
            PrintMaze(bfsMaze);
        }
        else Console.WriteLine("BFS: No path found.");

        // DFS solution
        var dfsPath = DFSSolve(startR, startC, endR, endC);
        if (dfsPath != null)
        {
            char[,] dfsMaze = (char[,])maze.Clone();
            foreach (var (r, c) in dfsPath)
                if (dfsMaze[r, c] == '.') dfsMaze[r, c] = '*';
            Console.WriteLine($"\nDFS Solution ({dfsPath.Count} steps):");
            PrintMaze(dfsMaze);
        }
        else Console.WriteLine("DFS: No path found.");
    }
}
