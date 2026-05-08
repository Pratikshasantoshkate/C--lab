using System;

// Delegate declarations
delegate int MathOperation(int a, int b);
delegate void Notify(string message);

class Button
{
    public string Label { get; set; }

    // Event using built-in EventHandler
    public event EventHandler Clicked;

    public Button(string label) => Label = label;

    public void Click()
    {
        Console.WriteLine($"Button '{Label}' was clicked.");
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}

class DelegatesAndEvents
{
    static int Add(int a, int b) => a + b;
    static int Subtract(int a, int b) => a - b;
    static int Multiply(int a, int b) => a * b;

    static void Main()
    {
        // Basic delegate
        MathOperation op = Add;
        Console.WriteLine($"Add(5, 3) = {op(5, 3)}");

        op = Subtract;
        Console.WriteLine($"Subtract(5, 3) = {op(5, 3)}");

        // Multicast delegate
        Notify notify = msg => Console.WriteLine($"[Email] {msg}");
        notify += msg => Console.WriteLine($"[SMS] {msg}");
        notify += msg => Console.WriteLine($"[Push] {msg}");

        Console.WriteLine("\nSending notifications:");
        notify("Your order has been shipped!");

        // Func and Action delegates
        Console.WriteLine("\nFunc delegates:");
        Func<int, int, int> multiply = (a, b) => a * b;
        Func<string, string> shout = s => s.ToUpper() + "!!!";
        Console.WriteLine($"Multiply(4, 5) = {multiply(4, 5)}");
        Console.WriteLine($"Shout(\"hello\") = {shout("hello")}");

        Action<string> log = msg => Console.WriteLine($"[LOG] {msg}");
        log("Application started.");

        // Events
        Console.WriteLine("\nEvent demo:");
        Button btn = new Button("Submit");
        btn.Clicked += (sender, e) => Console.WriteLine("  Handler 1: Form submitted!");
        btn.Clicked += (sender, e) => Console.WriteLine("  Handler 2: Logging click...");
        btn.Click();
    }
}
