using System;
using System.Collections.Generic;
using System.Linq;

class FunctionalProgramming
{
    // Pure functions
    static int Add(int a, int b) => a + b;
    static int Multiply(int a, int b) => a * b;
    static bool IsEven(int n) => n % 2 == 0;
    static int Square(int n) => n * n;

    // Higher-order functions
    static Func<int, int> Compose(Func<int, int> f, Func<int, int> g) => x => f(g(x));
    static Func<int, int> Partial(Func<int, int, int> f, int a) => b => f(a, b);
    static Func<T, T> Memoize<T>(Func<T, T> f)
    {
        var cache = new Dictionary<T, T>();
        return x =>
        {
            if (!cache.ContainsKey(x)) cache[x] = f(x);
            return cache[x];
        };
    }

    // Currying
    static Func<int, Func<int, int>> Curry(Func<int, int, int> f) => a => b => f(a, b);

    // Map, Filter, Reduce
    static IEnumerable<TResult> Map<T, TResult>(IEnumerable<T> source, Func<T, TResult> transform)
        => source.Select(transform);

    static IEnumerable<T> Filter<T>(IEnumerable<T> source, Func<T, bool> predicate)
        => source.Where(predicate);

    static TResult Reduce<T, TResult>(IEnumerable<T> source, TResult seed, Func<TResult, T, TResult> accumulator)
        => source.Aggregate(seed, accumulator);

    static void Main()
    {
        List<int> numbers = Enumerable.Range(1, 10).ToList();
        Console.WriteLine($"Numbers: [{string.Join(", ", numbers)}]");

        // Map
        var squares = Map(numbers, Square).ToList();
        Console.WriteLine($"Squares: [{string.Join(", ", squares)}]");

        // Filter
        var evens = Filter(numbers, IsEven).ToList();
        Console.WriteLine($"Evens: [{string.Join(", ", evens)}]");

        // Reduce
        int sum = Reduce(numbers, 0, (acc, n) => acc + n);
        int product = Reduce(numbers.Take(5), 1, (acc, n) => acc * n);
        Console.WriteLine($"Sum: {sum}, Product(1-5): {product}");

        // Function composition
        Func<int, int> doubleIt = x => x * 2;
        Func<int, int> addTen = x => x + 10;
        Func<int, int> doubleThenAdd = Compose(addTen, doubleIt);
        Console.WriteLine($"\nCompose(addTen, doubleIt)(5) = {doubleThenAdd(5)}");

        // Partial application
        Func<int, int> add5 = Partial(Add, 5);
        Func<int, int> triple = Partial(Multiply, 3);
        Console.WriteLine($"add5(10) = {add5(10)}");
        Console.WriteLine($"triple(7) = {triple(7)}");

        // Currying
        var curriedAdd = Curry(Add);
        var add10 = curriedAdd(10);
        Console.WriteLine($"curriedAdd(10)(20) = {add10(20)}");

        // Pipeline (method chaining)
        Console.WriteLine("\nPipeline: numbers -> filter even -> square -> sum");
        int result = numbers
            .Where(n => n % 2 == 0)
            .Select(n => n * n)
            .Sum();
        Console.WriteLine($"Result: {result}");
    }
}
