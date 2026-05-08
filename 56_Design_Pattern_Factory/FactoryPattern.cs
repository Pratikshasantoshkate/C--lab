using System;

// Product interface
interface INotification
{
    void Send(string recipient, string message);
    string Type { get; }
}

// Concrete products
class EmailNotification : INotification
{
    public string Type => "Email";
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[EMAIL] To: {recipient}");
        Console.WriteLine($"        Subject: Notification");
        Console.WriteLine($"        Body: {message}");
    }
}

class SMSNotification : INotification
{
    public string Type => "SMS";
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[SMS] To: {recipient} | {message}");
    }
}

class PushNotification : INotification
{
    public string Type => "Push";
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[PUSH] Device: {recipient} | Alert: {message}");
    }
}

class SlackNotification : INotification
{
    public string Type => "Slack";
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[SLACK] Channel: #{recipient} | {message}");
    }
}

// Factory
class NotificationFactory
{
    public static INotification Create(string type) => type.ToLower() switch
    {
        "email" => new EmailNotification(),
        "sms"   => new SMSNotification(),
        "push"  => new PushNotification(),
        "slack" => new SlackNotification(),
        _       => throw new ArgumentException($"Unknown notification type: {type}")
    };
}

// Abstract Factory
interface IUIFactory
{
    IButton CreateButton();
    ITextBox CreateTextBox();
}

interface IButton { void Render(); }
interface ITextBox { void Render(); }

class WindowsButton : IButton { public void Render() => Console.WriteLine("  [Windows Button]"); }
class WindowsTextBox : ITextBox { public void Render() => Console.WriteLine("  [Windows TextBox]"); }
class MacButton : IButton { public void Render() => Console.WriteLine("  (Mac Button)"); }
class MacTextBox : ITextBox { public void Render() => Console.WriteLine("  (Mac TextBox)"); }

class WindowsUIFactory : IUIFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ITextBox CreateTextBox() => new WindowsTextBox();
}

class MacUIFactory : IUIFactory
{
    public IButton CreateButton() => new MacButton();
    public ITextBox CreateTextBox() => new MacTextBox();
}

class FactoryPattern
{
    static void Main()
    {
        // Factory Method
        Console.WriteLine("=== Notification Factory ===");
        string[] types = { "email", "sms", "push", "slack" };
        foreach (string type in types)
        {
            INotification notif = NotificationFactory.Create(type);
            notif.Send("user@example.com", "Your order has been shipped!");
            Console.WriteLine();
        }

        // Abstract Factory
        Console.WriteLine("=== Abstract UI Factory ===");
        IUIFactory[] factories = { new WindowsUIFactory(), new MacUIFactory() };
        foreach (IUIFactory factory in factories)
        {
            Console.WriteLine($"\n{factory.GetType().Name.Replace("UIFactory", "")} UI:");
            factory.CreateButton().Render();
            factory.CreateTextBox().Render();
        }
    }
}
