using System;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}

class ExpressionTrees
{
    // Build expression dynamically
    static Func<T, bool> BuildFilter<T>(string propertyName, object value)
    {
        ParameterExpression param = Expression.Parameter(typeof(T), "x");
        MemberExpression property = Expression.Property(param, propertyName);
        ConstantExpression constant = Expression.Constant(Convert.ChangeType(value, property.Type));
        BinaryExpression equality = Expression.Equal(property, constant);
        return Expression.Lambda<Func<T, bool>>(equality, param).Compile();
    }

    // Build range filter
    static Func<T, bool> BuildRangeFilter<T>(string propertyName, double min, double max)
    {
        ParameterExpression param = Expression.Parameter(typeof(T), "x");
        MemberExpression property = Expression.Property(param, propertyName);
        BinaryExpression greaterThan = Expression.GreaterThanOrEqual(property, Expression.Constant(min));
        BinaryExpression lessThan = Expression.LessThanOrEqual(property, Expression.Constant(max));
        BinaryExpression and = Expression.AndAlso(greaterThan, lessThan);
        return Expression.Lambda<Func<T, bool>>(and, param).Compile();
    }

    // Combine expressions
    static Expression<Func<T, bool>> Combine<T>(
        Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right,
        bool useAnd = true)
    {
        ParameterExpression param = Expression.Parameter(typeof(T), "x");
        var leftBody = Expression.Invoke(left, param);
        var rightBody = Expression.Invoke(right, param);
        BinaryExpression combined = useAnd
            ? Expression.AndAlso(leftBody, rightBody)
            : Expression.OrElse(leftBody, rightBody);
        return Expression.Lambda<Func<T, bool>>(combined, param);
    }

    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Laptop",   Category = "Electronics", Price = 999.99, Stock = 10 },
            new Product { Name = "Phone",    Category = "Electronics", Price = 599.99, Stock = 25 },
            new Product { Name = "Desk",     Category = "Furniture",   Price = 299.99, Stock = 5  },
            new Product { Name = "Chair",    Category = "Furniture",   Price = 199.99, Stock = 15 },
            new Product { Name = "Notebook", Category = "Stationery",  Price = 4.99,   Stock = 100 },
            new Product { Name = "Monitor",  Category = "Electronics", Price = 349.99, Stock = 8  }
        };

        // Simple expression
        Console.WriteLine("=== Expression Trees ===\n");

        // Manual expression tree
        ParameterExpression p = Expression.Parameter(typeof(int), "x");
        Expression body = Expression.Add(Expression.Multiply(p, p), Expression.Constant(1));
        var func = Expression.Lambda<Func<int, int>>(body, p).Compile();
        Console.WriteLine("Expression: x => x*x + 1");
        for (int i = 1; i <= 5; i++)
            Console.WriteLine($"  f({i}) = {func(i)}");

        // Dynamic filter
        Console.WriteLine("\nDynamic filter - Category = 'Electronics':");
        var electronicsFilter = BuildFilter<Product>("Category", "Electronics");
        products.Where(electronicsFilter).ToList()
            .ForEach(p2 => Console.WriteLine($"  {p2.Name}: ${p2.Price}"));

        // Range filter
        Console.WriteLine("\nRange filter - Price between $200 and $700:");
        var priceFilter = BuildRangeFilter<Product>("Price", 200, 700);
        products.Where(priceFilter).ToList()
            .ForEach(p2 => Console.WriteLine($"  {p2.Name}: ${p2.Price}"));

        // Combined expressions
        Console.WriteLine("\nCombined: Electronics AND Price < $700:");
        Expression<Func<Product, bool>> isElectronics = p2 => p2.Category == "Electronics";
        Expression<Func<Product, bool>> isAffordable = p2 => p2.Price < 700;
        var combined = Combine(isElectronics, isAffordable);
        products.Where(combined.Compile()).ToList()
            .ForEach(p2 => Console.WriteLine($"  {p2.Name}: ${p2.Price}"));
    }
}
