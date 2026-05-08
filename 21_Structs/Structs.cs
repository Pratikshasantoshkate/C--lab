using System;

struct Point
{
    public double X { get; set; }
    public double Y { get; set; }

    public Point(double x, double y) { X = x; Y = y; }

    public double DistanceTo(Point other)
    {
        double dx = X - other.X;
        double dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public override string ToString() => $"({X}, {Y})";
}

struct Temperature
{
    private double celsius;

    public double Celsius
    {
        get => celsius;
        set => celsius = value;
    }

    public double Fahrenheit
    {
        get => celsius * 9 / 5 + 32;
        set => celsius = (value - 32) * 5 / 9;
    }

    public double Kelvin => celsius + 273.15;

    public Temperature(double celsius) { this.celsius = celsius; }

    public override string ToString() =>
        $"{Celsius:F1}°C = {Fahrenheit:F1}°F = {Kelvin:F2}K";
}

class Structs
{
    static void Main()
    {
        // Point struct
        Point p1 = new Point(0, 0);
        Point p2 = new Point(3, 4);
        Console.WriteLine($"Point 1: {p1}");
        Console.WriteLine($"Point 2: {p2}");
        Console.WriteLine($"Distance: {p1.DistanceTo(p2):F2}");

        // Temperature struct
        Console.WriteLine("\nTemperature Conversions:");
        double[] temps = { -40, 0, 20, 37, 100 };
        foreach (double t in temps)
        {
            Temperature temp = new Temperature(t);
            Console.WriteLine($"  {temp}");
        }
    }
}
