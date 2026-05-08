using System;

class MatrixOperations
{
    static void Print(int[,] m, string label)
    {
        Console.WriteLine($"{label}:");
        int rows = m.GetLength(0), cols = m.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            Console.Write("  ");
            for (int j = 0; j < cols; j++)
                Console.Write($"{m[i, j],4}");
            Console.WriteLine();
        }
    }

    static int[,] Add(int[,] a, int[,] b)
    {
        int r = a.GetLength(0), c = a.GetLength(1);
        int[,] result = new int[r, c];
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    static int[,] Multiply(int[,] a, int[,] b)
    {
        int r = a.GetLength(0), c = b.GetLength(1), k = a.GetLength(1);
        int[,] result = new int[r, c];
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                for (int p = 0; p < k; p++)
                    result[i, j] += a[i, p] * b[p, j];
        return result;
    }

    static int[,] Transpose(int[,] m)
    {
        int r = m.GetLength(0), c = m.GetLength(1);
        int[,] result = new int[c, r];
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                result[j, i] = m[i, j];
        return result;
    }

    static int Trace(int[,] m)
    {
        int sum = 0;
        for (int i = 0; i < m.GetLength(0); i++) sum += m[i, i];
        return sum;
    }

    static void Main()
    {
        int[,] A = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        int[,] B = { { 9, 8, 7 }, { 6, 5, 4 }, { 3, 2, 1 } };

        Print(A, "Matrix A");
        Print(B, "Matrix B");
        Print(Add(A, B), "A + B");
        Print(Multiply(A, B), "A * B");
        Print(Transpose(A), "Transpose of A");
        Console.WriteLine($"Trace of A: {Trace(A)}");
    }
}
