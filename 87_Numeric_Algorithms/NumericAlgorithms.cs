using System;

class NumericAlgorithms
{
    // Greatest Common Divisor
    static long GCD(long a, long b) => b == 0 ? a : GCD(b, a % b);

    // Least Common Multiple
    static long LCM(long a, long b) => a / GCD(a, b) * b;

    // Extended Euclidean Algorithm
    static long ExtendedGCD(long a, long b, out long x, out long y)
    {
        if (b == 0) { x = 1; y = 0; return a; }
        long g = ExtendedGCD(b, a % b, out long x1, out long y1);
        x = y1;
        y = x1 - (a / b) * y1;
        return g;
    }

    // Fast modular exponentiation
    static long ModPow(long base_, long exp, long mod)
    {
        long result = 1;
        base_ %= mod;
        while (exp > 0)
        {
            if ((exp & 1) == 1) result = result * base_ % mod;
            exp >>= 1;
            base_ = base_ * base_ % mod;
        }
        return result;
    }

    // Sieve of Eratosthenes
    static bool[] Sieve(int n)
    {
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; i * i <= n; i++)
            if (isPrime[i])
                for (int j = i * i; j <= n; j += i)
                    isPrime[j] = false;
        return isPrime;
    }

    // Newton's square root
    static double NewtonSqrt(double n, double tolerance = 1e-10)
    {
        if (n < 0) throw new ArgumentException("Cannot sqrt negative.");
        double x = n;
        while (Math.Abs(x * x - n) > tolerance)
            x = (x + n / x) / 2.0;
        return x;
    }

    // Euler's totient function
    static int EulerTotient(int n)
    {
        int result = n;
        for (int p = 2; p * p <= n; p++)
        {
            if (n % p == 0)
            {
                while (n % p == 0) n /= p;
                result -= result / p;
            }
        }
        if (n > 1) result -= result / n;
        return result;
    }

    // Integer square root (floor)
    static long ISqrt(long n)
    {
        if (n < 0) throw new ArgumentException();
        long x = (long)Math.Sqrt(n);
        while (x * x > n) x--;
        while ((x + 1) * (x + 1) <= n) x++;
        return x;
    }

    // Check perfect number
    static bool IsPerfect(int n)
    {
        if (n <= 1) return false;
        int sum = 1;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) { sum += i; if (i != n / i) sum += n / i; }
        return sum == n;
    }

    static void Main()
    {
        Console.WriteLine("=== GCD & LCM ===");
        long[][] pairs = { new[] { 48L, 18L }, new[] { 100L, 75L }, new[] { 17L, 13L } };
        foreach (var p in pairs)
            Console.WriteLine($"  GCD({p[0]},{p[1]}) = {GCD(p[0], p[1])},  LCM = {LCM(p[0], p[1])}");

        Console.WriteLine("\n=== Modular Exponentiation ===");
        Console.WriteLine($"  2^10 mod 1000 = {ModPow(2, 10, 1000)}");
        Console.WriteLine($"  3^100 mod 1000000007 = {ModPow(3, 100, 1000000007)}");

        Console.WriteLine("\n=== Newton's Square Root ===");
        double[] nums = { 2, 9, 144, 2.25 };
        foreach (double n in nums)
            Console.WriteLine($"  sqrt({n}) = {NewtonSqrt(n):F8}  (Math.Sqrt = {Math.Sqrt(n):F8})");

        Console.WriteLine("\n=== Perfect Numbers (up to 10000) ===");
        for (int i = 2; i <= 10000; i++)
            if (IsPerfect(i)) Console.Write($"  {i}");
        Console.WriteLine();

        Console.WriteLine("\n=== Euler's Totient ===");
        int[] totientNums = { 1, 6, 10, 12, 36 };
        foreach (int n in totientNums)
            Console.WriteLine($"  φ({n}) = {EulerTotient(n)}");

        Console.WriteLine("\n=== Primes up to 50 (Sieve) ===");
        bool[] isPrime = Sieve(50);
        for (int i = 2; i <= 50; i++)
            if (isPrime[i]) Console.Write($"  {i}");
        Console.WriteLine();
    }
}
