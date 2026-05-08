using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

class Address
{
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string ZipCode { get; set; }
}

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }
    public string Department { get; set; }
    public Address Address { get; set; }
    public List<string> Skills { get; set; }

    [JsonIgnore]
    public string InternalNote { get; set; } = "Confidential";
}

class SerializationJSON
{
    static void Main()
    {
        // Create object
        Employee emp = new Employee
        {
            Id = 1,
            Name = "Alice Johnson",
            Email = "alice@company.com",
            Age = 30,
            Salary = 75000,
            Department = "Engineering",
            Address = new Address
            {
                Street = "123 Main St",
                City = "San Francisco",
                Country = "USA",
                ZipCode = "94102"
            },
            Skills = new List<string> { "C#", "Python", "SQL", "Azure" }
        };

        // Serialize to JSON
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        string json = JsonSerializer.Serialize(emp, options);
        Console.WriteLine("Serialized JSON:");
        Console.WriteLine(json);

        // Deserialize from JSON
        Employee deserialized = JsonSerializer.Deserialize<Employee>(json, options);
        Console.WriteLine($"\nDeserialized:");
        Console.WriteLine($"  Name: {deserialized.Name}");
        Console.WriteLine($"  City: {deserialized.Address.City}");
        Console.WriteLine($"  Skills: {string.Join(", ", deserialized.Skills)}");
        Console.WriteLine($"  InternalNote: '{deserialized.InternalNote}' (was ignored in JSON)");

        // Serialize list
        List<Employee> team = new List<Employee>
        {
            emp,
            new Employee { Id = 2, Name = "Bob Smith", Department = "Marketing", Skills = new List<string> { "SEO", "Analytics" } }
        };

        string teamJson = JsonSerializer.Serialize(team, options);
        Console.WriteLine($"\nTeam JSON (length: {teamJson.Length} chars)");

        // Parse raw JSON
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;
        Console.WriteLine($"\nRaw parse - name: {root.GetProperty("name").GetString()}");
        Console.WriteLine($"Raw parse - department: {root.GetProperty("department").GetString()}");
    }
}
