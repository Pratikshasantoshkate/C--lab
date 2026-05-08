using System;
using System.Collections.Generic;
using System.Text;

class Pizza
{
    public string Size { get; set; }
    public string Crust { get; set; }
    public string Sauce { get; set; }
    public string Cheese { get; set; }
    public List<string> Toppings { get; set; } = new List<string>();
    public bool ExtraCheese { get; set; }
    public bool WellDone { get; set; }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Pizza: {Size} | Crust: {Crust} | Sauce: {Sauce} | Cheese: {Cheese}");
        if (Toppings.Count > 0) sb.AppendLine($"  Toppings: {string.Join(", ", Toppings)}");
        if (ExtraCheese) sb.AppendLine("  + Extra Cheese");
        if (WellDone) sb.AppendLine("  + Well Done");
        return sb.ToString();
    }
}

class PizzaBuilder
{
    private Pizza pizza = new Pizza();

    public PizzaBuilder SetSize(string size) { pizza.Size = size; return this; }
    public PizzaBuilder SetCrust(string crust) { pizza.Crust = crust; return this; }
    public PizzaBuilder SetSauce(string sauce) { pizza.Sauce = sauce; return this; }
    public PizzaBuilder SetCheese(string cheese) { pizza.Cheese = cheese; return this; }
    public PizzaBuilder AddTopping(string topping) { pizza.Toppings.Add(topping); return this; }
    public PizzaBuilder WithExtraCheese() { pizza.ExtraCheese = true; return this; }
    public PizzaBuilder WellDone() { pizza.WellDone = true; return this; }
    public Pizza Build() => pizza;
}

// HTTP Request Builder
class HttpRequest
{
    public string Method { get; set; }
    public string Url { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    public string Body { get; set; }
    public int TimeoutSeconds { get; set; } = 30;

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{Method} {Url}");
        foreach (var h in Headers) sb.AppendLine($"  {h.Key}: {h.Value}");
        if (!string.IsNullOrEmpty(Body)) sb.AppendLine($"  Body: {Body}");
        sb.AppendLine($"  Timeout: {TimeoutSeconds}s");
        return sb.ToString();
    }
}

class HttpRequestBuilder
{
    private HttpRequest request = new HttpRequest();

    public HttpRequestBuilder GET(string url) { request.Method = "GET"; request.Url = url; return this; }
    public HttpRequestBuilder POST(string url) { request.Method = "POST"; request.Url = url; return this; }
    public HttpRequestBuilder AddHeader(string key, string value) { request.Headers[key] = value; return this; }
    public HttpRequestBuilder WithBody(string body) { request.Body = body; return this; }
    public HttpRequestBuilder WithTimeout(int seconds) { request.TimeoutSeconds = seconds; return this; }
    public HttpRequestBuilder WithAuth(string token) => AddHeader("Authorization", $"Bearer {token}");
    public HttpRequestBuilder AsJSON() => AddHeader("Content-Type", "application/json");
    public HttpRequest Build() => request;
}

class BuilderPattern
{
    static void Main()
    {
        // Pizza builder
        Console.WriteLine("=== Pizza Builder ===");
        Pizza margherita = new PizzaBuilder()
            .SetSize("Large")
            .SetCrust("Thin")
            .SetSauce("Tomato")
            .SetCheese("Mozzarella")
            .AddTopping("Basil")
            .AddTopping("Olive Oil")
            .Build();
        Console.WriteLine(margherita);

        Pizza supreme = new PizzaBuilder()
            .SetSize("XL")
            .SetCrust("Thick")
            .SetSauce("BBQ")
            .SetCheese("Cheddar")
            .AddTopping("Pepperoni")
            .AddTopping("Mushrooms")
            .AddTopping("Bell Peppers")
            .AddTopping("Onions")
            .WithExtraCheese()
            .WellDone()
            .Build();
        Console.WriteLine(supreme);

        // HTTP Request builder
        Console.WriteLine("=== HTTP Request Builder ===");
        HttpRequest getRequest = new HttpRequestBuilder()
            .GET("https://api.example.com/users")
            .WithAuth("eyJhbGciOiJIUzI1NiJ9...")
            .AddHeader("Accept", "application/json")
            .WithTimeout(10)
            .Build();
        Console.WriteLine(getRequest);

        HttpRequest postRequest = new HttpRequestBuilder()
            .POST("https://api.example.com/users")
            .WithAuth("eyJhbGciOiJIUzI1NiJ9...")
            .AsJSON()
            .WithBody("{\"name\":\"Alice\",\"email\":\"alice@test.com\"}")
            .Build();
        Console.WriteLine(postRequest);
    }
}
