using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class RegularExpressions
{
    static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

    static bool IsValidPhone(string phone) =>
        Regex.IsMatch(phone, @"^\+?[\d\s\-\(\)]{7,15}$");

    static bool IsStrongPassword(string pwd) =>
        Regex.IsMatch(pwd, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");

    static bool IsValidURL(string url) =>
        Regex.IsMatch(url, @"^https?://[^\s/$.?#].[^\s]*$");

    static List<string> ExtractEmails(string text)
    {
        var matches = Regex.Matches(text, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        var emails = new List<string>();
        foreach (Match m in matches) emails.Add(m.Value);
        return emails;
    }

    static string MaskCreditCard(string number) =>
        Regex.Replace(number, @"\d(?=\d{4})", "*");

    static void Main()
    {
        // Email validation
        Console.WriteLine("Email Validation:");
        string[] emails = { "user@example.com", "invalid.email", "test@test.co.uk", "@missing.com" };
        foreach (string e in emails)
            Console.WriteLine($"  {e,-25}: {(IsValidEmail(e) ? "Valid" : "Invalid")}");

        // Phone validation
        Console.WriteLine("\nPhone Validation:");
        string[] phones = { "+1 555-123-4567", "123", "07911 123456", "not-a-phone" };
        foreach (string p in phones)
            Console.WriteLine($"  {p,-20}: {(IsValidPhone(p) ? "Valid" : "Invalid")}");

        // Password strength
        Console.WriteLine("\nPassword Strength:");
        string[] passwords = { "weak", "Better1!", "Str0ng@Pass", "NoSpecial1", "short@1A" };
        foreach (string pwd in passwords)
            Console.WriteLine($"  {pwd,-15}: {(IsStrongPassword(pwd) ? "Strong" : "Weak")}");

        // Extract emails from text
        string text = "Contact us at support@company.com or sales@company.org. CEO: ceo@company.com";
        Console.WriteLine($"\nExtracted emails from text:");
        ExtractEmails(text).ForEach(e => Console.WriteLine($"  {e}"));

        // Mask credit card
        string card = "4532015112830366";
        Console.WriteLine($"\nCredit card masking:");
        Console.WriteLine($"  Original: {card}");
        Console.WriteLine($"  Masked:   {MaskCreditCard(card)}");

        // Replace and transform
        string sentence = "The   quick   brown   fox";
        string normalized = Regex.Replace(sentence, @"\s+", " ");
        Console.WriteLine($"\nNormalized whitespace: '{normalized}'");
    }
}
