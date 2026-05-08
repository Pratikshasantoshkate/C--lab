using System;

class Vector2D
{
    public double X { get; }
    public double Y { get; }

    public Vector2D(double x, double y) { X = x; Y = y; }

    public double Magnitude => Math.Sqrt(X * X + Y * Y);

    public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
    public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
    public static Vector2D operator *(Vector2D v, double scalar) => new Vector2D(v.X * scalar, v.Y * scalar);
    public static Vector2D operator *(double scalar, Vector2D v) => v * scalar;
    public static double operator *(Vector2D a, Vector2D b) => a.X * b.X + a.Y * b.Y; // Dot product
    public static bool operator ==(Vector2D a, Vector2D b) => a.X == b.X && a.Y == b.Y;
    public static bool operator !=(Vector2D a, Vector2D b) => !(a == b);
    public static Vector2D operator -(Vector2D v) => new Vector2D(-v.X, -v.Y);

    public Vector2D Normalize() => Magnitude == 0 ? this : new Vector2D(X / Magnitude, Y / Magnitude);

    public override string ToString() => $"({X:F2}, {Y:F2})";
    public override bool Equals(object obj) => obj is Vector2D v && this == v;
    public override int GetHashCode() => HashCode.Combine(X, Y);
}

class Fraction
{
    public int Numerator { get; }
    public int Denominator { get; }

    public Fraction(int num, int den)
    {
        if (den == 0) throw new DivideByZeroException();
        int gcd = GCD(Math.Abs(num), Math.Abs(den));
        Numerator = (den < 0 ? -num : num) / gcd;
        Denominator = Math.Abs(den) / gcd;
    }

    static int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

    public static Fraction operator +(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
    public static Fraction operator -(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
    public static Fraction operator *(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
    public static Fraction operator /(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);

    public override string ToString() => Denominator == 1 ? $"{Numerator}" : $"{Numerator}/{Denominator}";
}

class OperatorOverloading
{
    static void Main()
    {
        // Vector operations
        Vector2D v1 = new Vector2D(3, 4);
        Vector2D v2 = new Vector2D(1, 2);

        Console.WriteLine($"v1 = {v1}, |v1| = {v1.Magnitude:F2}");
        Console.WriteLine($"v2 = {v2}, |v2| = {v2.Magnitude:F2}");
        Console.WriteLine($"v1 + v2 = {v1 + v2}");
        Console.WriteLine($"v1 - v2 = {v1 - v2}");
        Console.WriteLine($"v1 * 2  = {v1 * 2}");
        Console.WriteLine($"v1 · v2 = {v1 * v2}");
        Console.WriteLine($"-v1     = {-v1}");
        Console.WriteLine($"v1 == v2: {v1 == v2}");

        // Fraction operations
        Console.WriteLine("\nFraction Operations:");
        Fraction f1 = new Fraction(1, 2);
        Fraction f2 = new Fraction(1, 3);
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
    }
}
