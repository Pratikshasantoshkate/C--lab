using System;

// Component interface
interface ICoffee
{
    string GetDescription();
    double GetCost();
}

// Concrete component
class SimpleCoffee : ICoffee
{
    public string GetDescription() => "Simple Coffee";
    public double GetCost() => 1.00;
}

class Espresso : ICoffee
{
    public string GetDescription() => "Espresso";
    public double GetCost() => 1.50;
}

// Base decorator
abstract class CoffeeDecorator : ICoffee
{
    protected ICoffee coffee;
    public CoffeeDecorator(ICoffee coffee) => this.coffee = coffee;
    public virtual string GetDescription() => coffee.GetDescription();
    public virtual double GetCost() => coffee.GetCost();
}

// Concrete decorators
class Milk : CoffeeDecorator
{
    public Milk(ICoffee coffee) : base(coffee) { }
    public override string GetDescription() => coffee.GetDescription() + ", Milk";
    public override double GetCost() => coffee.GetCost() + 0.25;
}

class Sugar : CoffeeDecorator
{
    public Sugar(ICoffee coffee) : base(coffee) { }
    public override string GetDescription() => coffee.GetDescription() + ", Sugar";
    public override double GetCost() => coffee.GetCost() + 0.10;
}

class Vanilla : CoffeeDecorator
{
    public Vanilla(ICoffee coffee) : base(coffee) { }
    public override string GetDescription() => coffee.GetDescription() + ", Vanilla";
    public override double GetCost() => coffee.GetCost() + 0.50;
}

class WhippedCream : CoffeeDecorator
{
    public WhippedCream(ICoffee coffee) : base(coffee) { }
    public override string GetDescription() => coffee.GetDescription() + ", Whipped Cream";
    public override double GetCost() => coffee.GetCost() + 0.75;
}

class ExtraShot : CoffeeDecorator
{
    public ExtraShot(ICoffee coffee) : base(coffee) { }
    public override string GetDescription() => coffee.GetDescription() + ", Extra Shot";
    public override double GetCost() => coffee.GetCost() + 0.80;
}

// Text processing decorator
interface ITextProcessor
{
    string Process(string text);
}

class PlainText : ITextProcessor
{
    public string Process(string text) => text;
}

class UpperCaseDecorator : ITextProcessor
{
    private ITextProcessor processor;
    public UpperCaseDecorator(ITextProcessor p) => processor = p;
    public string Process(string text) => processor.Process(text).ToUpper();
}

class TrimDecorator : ITextProcessor
{
    private ITextProcessor processor;
    public TrimDecorator(ITextProcessor p) => processor = p;
    public string Process(string text) => processor.Process(text).Trim();
}

class ExclamationDecorator : ITextProcessor
{
    private ITextProcessor processor;
    public ExclamationDecorator(ITextProcessor p) => processor = p;
    public string Process(string text) => processor.Process(text) + "!!!";
}

class DecoratorPattern
{
    static void PrintCoffee(ICoffee coffee)
    {
        Console.WriteLine($"  {coffee.GetDescription()}");
        Console.WriteLine($"  Cost: ${coffee.GetCost():F2}\n");
    }

    static void Main()
    {
        Console.WriteLine("=== Coffee Decorator ===\n");

        ICoffee simple = new SimpleCoffee();
        PrintCoffee(simple);

        ICoffee withMilk = new Milk(new SimpleCoffee());
        PrintCoffee(withMilk);

        ICoffee fancy = new WhippedCream(new Vanilla(new Sugar(new Milk(new Espresso()))));
        PrintCoffee(fancy);

        ICoffee doubleShot = new ExtraShot(new ExtraShot(new Milk(new Espresso())));
        PrintCoffee(doubleShot);

        // Text processor decorator
        Console.WriteLine("=== Text Processor Decorator ===");
        ITextProcessor processor = new ExclamationDecorator(
            new UpperCaseDecorator(
                new TrimDecorator(
                    new PlainText())));

        string result = processor.Process("  hello world  ");
        Console.WriteLine($"Input:  '  hello world  '");
        Console.WriteLine($"Output: '{result}'");
    }
}
