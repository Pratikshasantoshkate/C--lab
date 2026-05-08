using System;
using System.Collections.Generic;
using System.Linq;

// Specification interface
interface ISpecification<T>
{
    bool IsSatisfiedBy(T item);
    ISpecification<T> And(ISpecification<T> other);
    ISpecification<T> Or(ISpecification<T> other);
    ISpecification<T> Not();
}

// Base specification
abstract class Specification<T> : ISpecification<T>
{
    public abstract bool IsSatisfiedBy(T item);

    public ISpecification<T> And(ISpecification<T> other) => new AndSpecification<T>(this, other);
    public ISpecification<T> Or(ISpecification<T> other)  => new OrSpecification<T>(this, other);
    public ISpecification<T> Not()                         => new NotSpecification<T>(this);
}

class AndSpecification<T> : Specification<T>
{
    private ISpecification<T> left, right;
    public AndSpecification(ISpecification<T> l, ISpecification<T> r) { left = l; right = r; }
    public override bool IsSatisfiedBy(T item) => left.IsSatisfiedBy(item) && right.IsSatisfiedBy(item);
}

class OrSpecification<T> : Specification<T>
{
    private ISpecification<T> left, right;
    public OrSpecification(ISpecification<T> l, ISpecification<T> r) { left = l; right = r; }
    public override bool IsSatisfiedBy(T item) => left.IsSatisfiedBy(item) || right.IsSatisfiedBy(item);
}

class NotSpecification<T> : Specification<T>
{
    private ISpecification<T> inner;
    public NotSpecification(ISpecification<T> inner) => this.inner = inner;
    public override bool IsSatisfiedBy(T item) => !inner.IsSatisfiedBy(item);
}

// Domain model
class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public double Rating { get; set; }
}

// Concrete specifications
class InStockSpec : Specification<Product>
{
    public override bool IsSatisfiedBy(Product p) => p.Stock > 0;
}

class ActiveSpec : Specification<Product>
{
    public override bool IsSatisfiedBy(Product p) => p.IsActive;
}

class PriceRangeSpec : Specification<Product>
{
    private double min, max;
    public PriceRangeSpec(double min, double max) { this.min = min; this.max = max; }
    public override bool IsSatisfiedBy(Product p) => p.Price >= min && p.Price <= max;
}

class CategorySpec : Specification<Product>
{
    private string category;
    public CategorySpec(string category) => this.category = category;
    public override bool IsSatisfiedBy(Product p) =>
        p.Category.Equals(category, StringComparison.OrdinalIgnoreCase);
}

class HighRatingSpec : Specification<Product>
{
    private double minRating;
    public HighRatingSpec(double minRating = 4.0) => this.minRating = minRating;
    public override bool IsSatisfiedBy(Product p) => p.Rating >= minRating;
}

// Repository using specifications
class ProductRepository
{
    private List<Product> products;

    public ProductRepository(List<Product> products) => this.products = products;

    public List<Product> Find(ISpecification<Product> spec) =>
        products.Where(p => spec.IsSatisfiedBy(p)).ToList();
}

class SpecificationPattern
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Laptop",    Category = "Electronics", Price = 999.99, Stock = 5,  IsActive = true,  Rating = 4.5 },
            new Product { Name = "Phone",     Category = "Electronics", Price = 599.99, Stock = 0,  IsActive = true,  Rating = 4.2 },
            new Product { Name = "Tablet",    Category = "Electronics", Price = 349.99, Stock = 8,  IsActive = true,  Rating = 3.8 },
            new Product { Name = "Desk",      Category = "Furniture",   Price = 299.99, Stock = 3,  IsActive = true,  Rating = 4.7 },
            new Product { Name = "Chair",     Category = "Furniture",   Price = 199.99, Stock = 10, IsActive = false, Rating = 4.1 },
            new Product { Name = "Headphones",Category = "Electronics", Price = 149.99, Stock = 15, IsActive = true,  Rating = 4.6 },
            new Product { Name = "Monitor",   Category = "Electronics", Price = 449.99, Stock = 0,  IsActive = true,  Rating = 4.3 },
        };

        ProductRepository repo = new ProductRepository(products);

        // Individual specs
        var inStock    = new InStockSpec();
        var active     = new ActiveSpec();
        var affordable = new PriceRangeSpec(0, 500);
        var electronics= new CategorySpec("Electronics");
        var highRating = new HighRatingSpec(4.4);

        void PrintResults(string label, ISpecification<Product> spec)
        {
            var results = repo.Find(spec);
            Console.WriteLine($"\n{label} ({results.Count} results):");
            results.ForEach(p => Console.WriteLine($"  {p.Name,-15} ${p.Price,7:F2}  Stock:{p.Stock,3}  Rating:{p.Rating}"));
        }

        PrintResults("In Stock", inStock);
        PrintResults("Active Electronics", electronics.And(active));
        PrintResults("Affordable & In Stock & High Rating", affordable.And(inStock).And(highRating));
        PrintResults("Electronics OR Furniture (active, in stock)", electronics.Or(new CategorySpec("Furniture")).And(active).And(inStock));
        PrintResults("NOT Electronics (in stock)", electronics.Not().And(inStock));
    }
}
