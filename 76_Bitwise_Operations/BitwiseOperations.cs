using System;

class BitwiseOperations
{
    static string ToBinary(int n, int bits = 8) =>
        Convert.ToString(n, 2).PadLeft(bits, '0');

    static void Main()
    {
        int a = 0b_1010_1100; // 172
        int b = 0b_0011_1010; // 58

        Console.WriteLine($"a = {a,4} = {ToBinary(a)}");
        Console.WriteLine($"b = {b,4} = {ToBinary(b)}");
        Console.WriteLine();

        Console.WriteLine($"a & b  = {a & b,4} = {ToBinary(a & b)}  (AND)");
        Console.WriteLine($"a | b  = {a | b,4} = {ToBinary(a | b)}  (OR)");
        Console.WriteLine($"a ^ b  = {a ^ b,4} = {ToBinary(a ^ b)}  (XOR)");
        Console.WriteLine($"~a     = {~a,4} = {ToBinary(~a)}  (NOT)");
        Console.WriteLine($"a << 2 = {a << 2,4} = {ToBinary(a << 2, 10)}  (Left shift)");
        Console.WriteLine($"a >> 2 = {a >> 2,4} = {ToBinary(a >> 2)}  (Right shift)");

        // Practical uses
        Console.WriteLine("\n--- Practical Uses ---");

        // Check if even/odd
        for (int i = 0; i <= 5; i++)
            Console.WriteLine($"  {i} is {((i & 1) == 0 ? "even" : "odd")}");

        // Power of 2 check
        int[] nums = { 1, 2, 3, 4, 8, 16, 15, 32 };
        Console.WriteLine("\nPower of 2 check:");
        foreach (int n in nums)
            Console.WriteLine($"  {n,3}: {(n > 0 && (n & (n - 1)) == 0 ? "Yes" : "No")}");

        // Set, clear, toggle bits
        int flags = 0;
        Console.WriteLine($"\nFlags: {ToBinary(flags)}");
        flags |= (1 << 2);  // Set bit 2
        Console.WriteLine($"Set bit 2: {ToBinary(flags)}");
        flags |= (1 << 5);  // Set bit 5
        Console.WriteLine($"Set bit 5: {ToBinary(flags)}");
        flags &= ~(1 << 2); // Clear bit 2
        Console.WriteLine($"Clear bit 2: {ToBinary(flags)}");
        flags ^= (1 << 5);  // Toggle bit 5
        Console.WriteLine($"Toggle bit 5: {ToBinary(flags)}");

        // Count set bits (Brian Kernighan's algorithm)
        int x = 0b_10110101;
        int count = 0;
        int temp = x;
        while (temp != 0) { temp &= (temp - 1); count++; }
        Console.WriteLine($"\nSet bits in {ToBinary(x)}: {count}");

        // Swap without temp
        int p = 42, q = 17;
        Console.WriteLine($"\nBefore swap: p={p}, q={q}");
        p ^= q; q ^= p; p ^= q;
        Console.WriteLine($"After swap:  p={p}, q={q}");
    }
}
