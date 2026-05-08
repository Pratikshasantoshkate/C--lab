using System;
using System.Reflection;
using System.Collections.Generic;

// Custom attributes
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
class DescriptionAttribute : Attribute
{
    public string Text { get; }
    public DescriptionAttribute(string text) => Text = text;
}

[AttributeUsage(AttributeTargets.Property)]
class RequiredAttribute : Attribute { }

[Description("A sample class for reflection demo")]
class SampleClass
{
    [Required]
    public string Name { get; set; }

    public int Age { get; set; }

    private string secret = "hidden";

    public SampleClass() { }
    public SampleClass(string name, int age) { Name = name; Age = age; }

    [Description("Greets the user")]
    public string Greet() => $"Hello, I'm {Name}!";

    public int Add(int a, int b) => a + b;

    private void PrivateMethod() => Console.WriteLine("Private method called!");
}

class Reflection
{
    static void InspectType(Type type)
    {
        Console.WriteLine($"\n=== Inspecting: {type.Name} ===");

        // Custom attributes
        var descAttr = type.GetCustomAttribute<DescriptionAttribute>();
        if (descAttr != null)
            Console.WriteLine($"Description: {descAttr.Text}");

        // Properties
        Console.WriteLine("\nProperties:");
        foreach (PropertyInfo prop in type.GetProperties())
        {
            bool required = prop.GetCustomAttribute<RequiredAttribute>() != null;
            Console.WriteLine($"  {prop.PropertyType.Name} {prop.Name}{(required ? " [Required]" : "")}");
        }

        // Methods
        Console.WriteLine("\nPublic Methods:");
        foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            var desc = method.GetCustomAttribute<DescriptionAttribute>();
            string descText = desc != null ? $" // {desc.Text}" : "";
            var parameters = method.GetParameters();
            string paramStr = string.Join(", ", Array.ConvertAll(parameters, p => $"{p.ParameterType.Name} {p.Name}"));
            Console.WriteLine($"  {method.ReturnType.Name} {method.Name}({paramStr}){descText}");
        }

        // Constructors
        Console.WriteLine("\nConstructors:");
        foreach (ConstructorInfo ctor in type.GetConstructors())
        {
            var parameters = ctor.GetParameters();
            string paramStr = string.Join(", ", Array.ConvertAll(parameters, p => $"{p.ParameterType.Name} {p.Name}"));
            Console.WriteLine($"  {type.Name}({paramStr})");
        }
    }

    static void Main()
    {
        Type type = typeof(SampleClass);
        InspectType(type);

        // Create instance via reflection
        Console.WriteLine("\n=== Dynamic Instantiation ===");
        object instance = Activator.CreateInstance(type, "Alice", 30);
        Console.WriteLine($"Created: {instance}");

        // Invoke method via reflection
        MethodInfo greetMethod = type.GetMethod("Greet");
        string result = (string)greetMethod.Invoke(instance, null);
        Console.WriteLine($"Greet(): {result}");

        MethodInfo addMethod = type.GetMethod("Add");
        int sum = (int)addMethod.Invoke(instance, new object[] { 10, 20 });
        Console.WriteLine($"Add(10, 20): {sum}");

        // Get/Set property via reflection
        PropertyInfo nameProp = type.GetProperty("Name");
        Console.WriteLine($"Name property: {nameProp.GetValue(instance)}");
        nameProp.SetValue(instance, "Bob");
        Console.WriteLine($"After set: {nameProp.GetValue(instance)}");

        // Access private field
        FieldInfo secretField = type.GetField("secret", BindingFlags.NonPublic | BindingFlags.Instance);
        Console.WriteLine($"Private field 'secret': {secretField.GetValue(instance)}");

        // Invoke private method
        MethodInfo privateMethod = type.GetMethod("PrivateMethod", BindingFlags.NonPublic | BindingFlags.Instance);
        privateMethod.Invoke(instance, null);
    }
}
