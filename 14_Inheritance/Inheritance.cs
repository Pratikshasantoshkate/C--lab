using System;

// Base class
class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{Name} makes a sound.");
    }

    public void Breathe() => Console.WriteLine($"{Name} is breathing.");
}

// Derived classes
class Dog : Animal
{
    public string Breed { get; set; }

    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
    }

    public override void Speak() => Console.WriteLine($"{Name} says: Woof! Woof!");
    public void Fetch() => Console.WriteLine($"{Name} fetches the ball!");
}

class Cat : Animal
{
    public bool IsIndoor { get; set; }

    public Cat(string name, int age, bool isIndoor) : base(name, age)
    {
        IsIndoor = isIndoor;
    }

    public override void Speak() => Console.WriteLine($"{Name} says: Meow!");
    public void Purr() => Console.WriteLine($"{Name} is purring...");
}

class Bird : Animal
{
    public double WingSpan { get; set; }

    public Bird(string name, int age, double wingSpan) : base(name, age)
    {
        WingSpan = wingSpan;
    }

    public override void Speak() => Console.WriteLine($"{Name} says: Tweet! Tweet!");
    public void Fly() => Console.WriteLine($"{Name} is flying with {WingSpan}m wingspan!");
}

class Inheritance
{
    static void Main()
    {
        Animal[] animals = {
            new Dog("Rex", 3, "German Shepherd"),
            new Cat("Whiskers", 5, true),
            new Bird("Tweety", 2, 0.3)
        };

        foreach (Animal a in animals)
        {
            Console.WriteLine($"\n--- {a.Name} (Age: {a.Age}) ---");
            a.Speak();
            a.Breathe();

            if (a is Dog dog) dog.Fetch();
            if (a is Cat cat) cat.Purr();
            if (a is Bird bird) bird.Fly();
        }
    }
}
