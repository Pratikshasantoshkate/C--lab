using System;

// Interfaces
interface IShape
{
    double Area();
    double Perimeter();
    void Display();
}

interface IResizable
{
    void Scale(double factor);
}

// Implementations
class Circle : IShape, IResizable
{
    public double Radius { get; private set; }

    public Circle(double radius) => Radius = radius;

    public double Area() => Math.PI * Radius * Radius;
    public double Perimeter() => 2 * Math.PI * Radius;
    public void Scale(double factor) => Radius *= factor;

    public void Display()
    {
        Console.WriteLine($"Circle  | Radius: {Radius:F2} | Area: {Area():F2} | Perimeter: {Perimeter():F2}");
    }
}

class Rectangle : IShape, IResizable
{
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public double Area() => Width * Height;
    public double Perimeter() => 2 * (Width + Height);
    public void Scale(double factor) { Width *= factor; Height *= factor; }

    public void Display()
    {
        Console.WriteLine($"Rect    | {Width:F2}x{Height:F2} | Area: {Area():F2} | Perimeter: {Perimeter():F2}");
    }
}

class Triangle : IShape
{
    public double A { get; set; }
    public double B { get; set; }
    public double C { get; set; }

    public Triangle(double a, double b, double c) { A = a; B = b; C = c; }

    public double Perimeter() => A + B + C;
    public double Area()
    {
        double s = Perimeter() / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }

    public void Display()
    {
        Console.WriteLine($"Triangle| Sides: {A},{B},{C} | Area: {Area():F2} | Perimeter: {Perimeter():F2}");
    }
}

class Interfaces
{
    static void Main()
    {
        IShape[] shapes = {
            new Circle(5),
            new Rectangle(4, 6),
            new Triangle(3, 4, 5)
        };

        Console.WriteLine("--- Shapes ---");
        foreach (IShape shape in shapes)
            shape.Display();

        Console.WriteLine("\n--- After Scaling x2 ---");
        foreach (IShape shape in shapes)
        {
            if (shape is IResizable r) r.Scale(2);
            shape.Display();
        }
    }
}
