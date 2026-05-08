using System;

class Shape { }
class Circle : Shape { public double Radius { get; init; } }
class Rectangle : Shape { public double Width { get; init; } public double Height { get; init; } }
class Triangle : Shape { public double Base { get; init; } public double Height { get; init; } }

class PatternMatching
{
    static double GetArea(Shape shape) => shape switch
    {
        Circle c                    => Math.PI * c.Radius * c.Radius,
        Rectangle r                 => r.Width * r.Height,
        Triangle t                  => 0.5 * t.Base * t.Height,
        null                        => throw new ArgumentNullException(nameof(shape)),
        _                           => throw new ArgumentException("Unknown shape")
    };

    static string ClassifyNumber(int n) => n switch
    {
        0                           => "Zero",
        < 0                         => "Negative",
        > 0 and <= 10               => "Small positive",
        > 10 and <= 100             => "Medium positive",
        _                           => "Large positive"
    };

    static string DescribeObject(object obj) => obj switch
    {
        int i when i > 0            => $"Positive integer: {i}",
        int i                       => $"Non-positive integer: {i}",
        string s when s.Length > 5  => $"Long string: '{s}'",
        string s                    => $"Short string: '{s}'",
        double d                    => $"Double: {d:F2}",
        bool b                      => $"Boolean: {b}",
        null                        => "Null value",
        _                           => $"Unknown type: {obj.GetType().Name}"
    };

    static void Main()
    {
        // Shape pattern matching
        Shape[] shapes = {
            new Circle { Radius = 5 },
            new Rectangle { Width = 4, Height = 6 },
            new Triangle { Base = 3, Height = 8 }
        };

        Console.WriteLine("Shape Areas:");
        foreach (var shape in shapes)
            Console.WriteLine($"  {shape.GetType().Name}: {GetArea(shape):F2}");

        // Number classification
        Console.WriteLine("\nNumber Classification:");
        int[] nums = { -5, 0, 7, 50, 500 };
        foreach (int n in nums)
            Console.WriteLine($"  {n}: {ClassifyNumber(n)}");

        // Object pattern matching
        Console.WriteLine("\nObject Description:");
        object[] objects = { 42, -3, "Hi", "Hello World", 3.14, true, null };
        foreach (object obj in objects)
            Console.WriteLine($"  {DescribeObject(obj)}");
    }
}
