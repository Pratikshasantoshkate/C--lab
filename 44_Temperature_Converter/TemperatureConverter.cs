using System;

class TemperatureConverter
{
    // Conversion methods
    static double CelsiusToFahrenheit(double c) => c * 9.0 / 5.0 + 32;
    static double FahrenheitToCelsius(double f) => (f - 32) * 5.0 / 9.0;
    static double CelsiusToKelvin(double c) => c + 273.15;
    static double KelvinToCelsius(double k) => k - 273.15;
    static double FahrenheitToKelvin(double f) => CelsiusToKelvin(FahrenheitToCelsius(f));
    static double KelvinToFahrenheit(double k) => CelsiusToFahrenheit(KelvinToCelsius(k));

    static void PrintAllConversions(double value, string unit)
    {
        double celsius, fahrenheit, kelvin;

        switch (unit.ToUpper())
        {
            case "C":
                celsius = value;
                fahrenheit = CelsiusToFahrenheit(value);
                kelvin = CelsiusToKelvin(value);
                break;
            case "F":
                celsius = FahrenheitToCelsius(value);
                fahrenheit = value;
                kelvin = FahrenheitToKelvin(value);
                break;
            case "K":
                celsius = KelvinToCelsius(value);
                fahrenheit = KelvinToFahrenheit(value);
                kelvin = value;
                break;
            default:
                Console.WriteLine("Unknown unit."); return;
        }

        Console.WriteLine($"  {value}°{unit} = {celsius:F2}°C = {fahrenheit:F2}°F = {kelvin:F2}K");
    }

    static void Main()
    {
        Console.WriteLine("=== Temperature Converter ===\n");

        // Common reference points
        Console.WriteLine("Common Reference Points:");
        PrintAllConversions(0, "C");
        PrintAllConversions(100, "C");
        PrintAllConversions(37, "C");    // Body temperature
        PrintAllConversions(-40, "C");   // Same in C and F
        PrintAllConversions(212, "F");   // Boiling point
        PrintAllConversions(32, "F");    // Freezing point
        PrintAllConversions(0, "K");     // Absolute zero
        PrintAllConversions(273.15, "K"); // 0°C in Kelvin

        // Interactive
        Console.WriteLine("\n--- Interactive Converter ---");
        Console.Write("Enter temperature value: ");
        double temp = double.Parse(Console.ReadLine());
        Console.Write("Enter unit (C/F/K): ");
        string unit = Console.ReadLine();
        PrintAllConversions(temp, unit);
    }
}
