using System;
using System.Collections.Generic;

class ATMAccount
{
    public string AccountNumber { get; }
    public string PIN { get; private set; }
    public string HolderName { get; }
    private double balance;
    private List<string> transactions = new List<string>();

    public double Balance => balance;

    public ATMAccount(string number, string pin, string name, double initialBalance)
    {
        AccountNumber = number;
        PIN = pin;
        HolderName = name;
        balance = initialBalance;
    }

    public bool VerifyPIN(string pin) => PIN == pin;

    public bool Deposit(double amount)
    {
        if (amount <= 0) return false;
        balance += amount;
        transactions.Add($"DEPOSIT  +${amount:F2}  Balance: ${balance:F2}");
        return true;
    }

    public bool Withdraw(double amount)
    {
        if (amount <= 0 || amount > balance) return false;
        balance -= amount;
        transactions.Add($"WITHDRAW -${amount:F2}  Balance: ${balance:F2}");
        return true;
    }

    public void PrintMiniStatement()
    {
        Console.WriteLine($"\n  Account: {AccountNumber}");
        Console.WriteLine($"  Holder:  {HolderName}");
        Console.WriteLine($"  Balance: ${Balance:F2}");
        Console.WriteLine("  Last 5 transactions:");
        int start = Math.Max(0, transactions.Count - 5);
        for (int i = start; i < transactions.Count; i++)
            Console.WriteLine($"    {transactions[i]}");
    }
}

class SimpleATM
{
    static Dictionary<string, ATMAccount> accounts = new Dictionary<string, ATMAccount>
    {
        { "1001", new ATMAccount("1001", "1234", "Alice Johnson", 5000) },
        { "1002", new ATMAccount("1002", "5678", "Bob Smith", 3200) }
    };

    static ATMAccount Login()
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            Console.Write("Enter Account Number: ");
            string accNum = Console.ReadLine();

            if (!accounts.ContainsKey(accNum))
            {
                Console.WriteLine("Account not found.");
                continue;
            }

            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            if (accounts[accNum].VerifyPIN(pin))
                return accounts[accNum];

            Console.WriteLine($"Wrong PIN. {2 - attempt} attempt(s) remaining.");
        }
        return null;
    }

    static void Main()
    {
        Console.WriteLine("=== Welcome to C# ATM ===\n");

        ATMAccount account = Login();
        if (account == null)
        {
            Console.WriteLine("Card blocked. Contact your bank.");
            return;
        }

        Console.WriteLine($"\nWelcome, {account.HolderName}!");

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n--- ATM Menu ---");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Mini Statement");
            Console.WriteLine("5. Exit");
            Console.Write("Select: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine($"Balance: ${account.Balance:F2}");
                    break;
                case "2":
                    Console.Write("Deposit amount: $");
                    if (double.TryParse(Console.ReadLine(), out double dep))
                        Console.WriteLine(account.Deposit(dep) ? $"Deposited ${dep:F2}" : "Invalid amount.");
                    break;
                case "3":
                    Console.Write("Withdraw amount: $");
                    if (double.TryParse(Console.ReadLine(), out double wit))
                        Console.WriteLine(account.Withdraw(wit) ? $"Dispensing ${wit:F2}" : "Insufficient funds or invalid amount.");
                    break;
                case "4":
                    account.PrintMiniStatement();
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("Thank you. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
