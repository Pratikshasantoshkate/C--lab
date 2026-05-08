using System;
using System.Collections.Generic;

class PrimeNumbers
{
    // Basic primality test
    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i <= Math.Sqrt(n); i += 2)
            if (n % i == 0) return false;
        return true;
    }

    // Sieve of Eratosthenes
    static List<int> SieveOfEratosthenes(int limit)
    {
        bool[] isComposite = new bool[limit + 1];
        List<int> primes = new List<int>();

        for (int i = 2; i <= limit; i++)
        {
            if (!isComposite[i])
            {
                primes.Add(i);
                for (long j = (long)i * i; j <= limit; j += i)
                    isComposite[j] = true;
            }
        }
        return primes;
    }

    // Prime factorization
    static List<int> PrimeFactors(int n)
    {
        List<int> factors = new List<int>();
        for (int i = 2; i * i <= n; i++)
            while (n % i == 0) { factors.Add(i); n /= i; }
        if (n > 1) factors.Add(n);
        return factors;
    }

    // Next prime after n
    static int NextPrime(int n)
    {
        int candidate = n + 1;
        while (!IsPrime(candidate)) candidate++;
        return candidate;
    }

    static void Main()
    {
        // Check specific numbers
        int[] testNums = { 1, 2, 7, 15, 17, 97, 100 };
        Console.WriteLine("Primality Tests:");
        foreach (int n in testNums)
            Console.WriteLine($"  {n}: {(IsPrime(n) ? "Prime" : "Not prime")}");

        // Sieve
        Console.WriteLine("\nPrimes up to 100 (Sieve of Eratosthenes):");
        List<int> primes = SieveOfEratosthenes(100);
        Console.WriteLine(string.Join(", ", primes));
        Console.WriteLine($"Count: {primes.Count}");

        // Prime factorization
        Console.WriteLine("\nPrime Factorizations:");
        int[] nums = { 12, 36, 100, 360, 1024 };
        foreach (int n in nums)
        {
            List<int> factors = PrimeFactors(n);
            Console.WriteLine($"  {n} = {string.Join(" × ", factors)}");
        }

        // Next prime
        Console.WriteLine("\nNext prime after:");
        int[] after = { 10, 20, 50, 100 };
        foreach (int n in after)
            Console.WriteLine($"  {n} -> {NextPrime(n)}");
    }
}
