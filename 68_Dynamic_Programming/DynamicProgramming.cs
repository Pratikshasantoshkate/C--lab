using System;

class DynamicProgramming
{
    // 1. Fibonacci with memoization
    static long[] fibMemo;
    static long Fib(int n)
    {
        if (n <= 1) return n;
        if (fibMemo[n] != -1) return fibMemo[n];
        return fibMemo[n] = Fib(n - 1) + Fib(n - 2);
    }

    // 2. 0/1 Knapsack
    static int Knapsack(int[] weights, int[] values, int capacity)
    {
        int n = weights.Length;
        int[,] dp = new int[n + 1, capacity + 1];

        for (int i = 1; i <= n; i++)
            for (int w = 0; w <= capacity; w++)
            {
                dp[i, w] = dp[i - 1, w];
                if (weights[i - 1] <= w)
                    dp[i, w] = Math.Max(dp[i, w], dp[i - 1, w - weights[i - 1]] + values[i - 1]);
            }
        return dp[n, capacity];
    }

    // 3. Longest Common Subsequence
    static int LCS(string a, string b)
    {
        int m = a.Length, n = b.Length;
        int[,] dp = new int[m + 1, n + 1];
        for (int i = 1; i <= m; i++)
            for (int j = 1; j <= n; j++)
                dp[i, j] = a[i - 1] == b[j - 1] ? dp[i - 1, j - 1] + 1 : Math.Max(dp[i - 1, j], dp[i, j - 1]);
        return dp[m, n];
    }

    // 4. Coin Change (minimum coins)
    static int CoinChange(int[] coins, int amount)
    {
        int[] dp = new int[amount + 1];
        Array.Fill(dp, amount + 1);
        dp[0] = 0;
        for (int i = 1; i <= amount; i++)
            foreach (int coin in coins)
                if (coin <= i) dp[i] = Math.Min(dp[i], dp[i - coin] + 1);
        return dp[amount] > amount ? -1 : dp[amount];
    }

    // 5. Longest Increasing Subsequence
    static int LIS(int[] arr)
    {
        int n = arr.Length;
        int[] dp = new int[n];
        Array.Fill(dp, 1);
        for (int i = 1; i < n; i++)
            for (int j = 0; j < i; j++)
                if (arr[j] < arr[i]) dp[i] = Math.Max(dp[i], dp[j] + 1);
        return dp.Max();
    }

    // 6. Edit Distance (Levenshtein)
    static int EditDistance(string a, string b)
    {
        int m = a.Length, n = b.Length;
        int[,] dp = new int[m + 1, n + 1];
        for (int i = 0; i <= m; i++) dp[i, 0] = i;
        for (int j = 0; j <= n; j++) dp[0, j] = j;
        for (int i = 1; i <= m; i++)
            for (int j = 1; j <= n; j++)
                dp[i, j] = a[i - 1] == b[j - 1] ? dp[i - 1, j - 1]
                    : 1 + Math.Min(dp[i - 1, j - 1], Math.Min(dp[i - 1, j], dp[i, j - 1]));
        return dp[m, n];
    }

    static void Main()
    {
        // Fibonacci
        fibMemo = new long[51];
        Array.Fill(fibMemo, -1);
        Console.WriteLine("Fibonacci (DP):");
        for (int i = 0; i <= 10; i++) Console.Write($"{Fib(i)} ");
        Console.WriteLine($"\nFib(50) = {Fib(50)}");

        // Knapsack
        int[] weights = { 2, 3, 4, 5 };
        int[] values  = { 3, 4, 5, 6 };
        Console.WriteLine($"\nKnapsack (capacity=5): {Knapsack(weights, values, 5)}");
        Console.WriteLine($"Knapsack (capacity=8): {Knapsack(weights, values, 8)}");

        // LCS
        Console.WriteLine($"\nLCS('ABCBDAB', 'BDCAB') = {LCS("ABCBDAB", "BDCAB")}");

        // Coin Change
        int[] coins = { 1, 5, 10, 25 };
        Console.WriteLine($"\nCoin Change:");
        Console.WriteLine($"  Amount 30: {CoinChange(coins, 30)} coins");
        Console.WriteLine($"  Amount 11: {CoinChange(coins, 11)} coins");

        // LIS
        int[] arr = { 10, 9, 2, 5, 3, 7, 101, 18 };
        Console.WriteLine($"\nLIS of [{string.Join(", ", arr)}] = {LIS(arr)}");

        // Edit Distance
        Console.WriteLine($"\nEdit Distance:");
        Console.WriteLine($"  'kitten' -> 'sitting': {EditDistance("kitten", "sitting")}");
        Console.WriteLine($"  'sunday' -> 'saturday': {EditDistance("sunday", "saturday")}");
    }
}
