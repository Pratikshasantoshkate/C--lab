using System;

abstract class Shape
{
    public string Color { get; set; }

    protected Shape(string color) => Color = color;

    // Abstract methods - must be implemented
    public abstract double Area();
    public abstract double Perimeter();

    // Concrete method - shared behavior
    public void PrintInfo()
    {
        Console.WriteLine($"Shape: {GetType().Name}");
        Console.WriteLine($"Color: {Color}");
        Console.WriteLine($"Area: {Area():F2}");
        Console.WriteLine($"Perimeter: {Perimeter():F2}");
    }
}

class Circle : Shape
{
    public double Radius { get; }
    public Circle(double radius, string color) : base(color) => Radius = radius;
    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;
}

class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(double w, double h, string color) : base(color) { Width = w; Height = h; }
    public override double Area() => Width * Height;
    public override double Perimeter() => 2 * (Width + Height);
}

class EquilateralTriangle : Shape
{
    public double Side { get; }
    public EquilateralTriangle(double side, string color) : base(color) => Side = side;
    public override double Area() => (Math.Sqrt(3) / 4) * Side * Side;
    public override double Perimeter() => 3 * Side;
}

class AbstractClasses
{
    static void Main()
    {
        Shape[] shapes = {
            new Circle(5, "Red"),
            new Rectangle(4, 6, "Blue"),
            new EquilateralTriangle(8, "Green")
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(new string('-', 30));
            shape.PrintInfo();
        }

        Console.WriteLine(new string('-', 30));
        Console.WriteLine($"\nTotal area: {shapes.Sum(s => s.Area()):F2}");
    }
}
