using System;

class Person
{
    // Fields
    private string name;
    private int age;

    // Properties
    public string Name
    {
        get => name;
        set => name = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
    }

    public int Age
    {
        get => age;
        set => age = value >= 0 ? value : 0;
    }

    // Constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Method
    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {Age} years old.");
    }

    public string GetInfo() => $"Person[Name={Name}, Age={Age}]";
}

class Car
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Speed { get; private set; }

    public Car(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        Speed = 0;
    }

    public void Accelerate(double amount) => Speed += amount;
    public void Brake(double amount) => Speed = Math.Max(0, Speed - amount);

    public override string ToString() =>
        $"{Year} {Make} {Model} - Speed: {Speed} km/h";
}

class ClassesAndObjects
{
    static void Main()
    {
        // Person objects
        Person p1 = new Person("Alice", 30);
        Person p2 = new Person("Bob", 25);

        p1.Introduce();
        p2.Introduce();
        Console.WriteLine(p1.GetInfo());

        // Car object
        Console.WriteLine();
        Car car = new Car("Toyota", "Corolla", 2022);
        Console.WriteLine(car);
        car.Accelerate(60);
        car.Accelerate(40);
        Console.WriteLine(car);
        car.Brake(30);
        Console.WriteLine(car);
    }
}
