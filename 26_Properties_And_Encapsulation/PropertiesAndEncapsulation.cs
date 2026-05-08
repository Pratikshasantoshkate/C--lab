using System;

class BankAccount
{
    private string accountNumber;
    private double balance;
    private string ownerName;
    private List<string> transactions = new List<string>();

    // Read-only property
    public string AccountNumber => accountNumber;

    // Property with validation
    public string OwnerName
    {
        get => ownerName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Owner name cannot be empty.");
            ownerName = value;
        }
    }

    // Read-only balance
    public double Balance => balance;

    public BankAccount(string owner, double initialDeposit = 0)
    {
        accountNumber = Guid.NewGuid().ToString("N")[..8].ToUpper();
        OwnerName = owner;
        if (initialDeposit > 0) Deposit(initialDeposit);
    }

    public void Deposit(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit must be positive.");
        balance += amount;
        transactions.Add($"+ ${amount:F2} | Balance: ${balance:F2}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal must be positive.");
        if (amount > balance) throw new InvalidOperationException("Insufficient funds.");
        balance -= amount;
        transactions.Add($"- ${amount:F2} | Balance: ${balance:F2}");
    }

    public void PrintStatement()
    {
        Console.WriteLine($"\n=== Account Statement ===");
        Console.WriteLine($"Account: {AccountNumber}");
        Console.WriteLine($"Owner:   {OwnerName}");
        Console.WriteLine("Transactions:");
        foreach (string t in transactions)
            Console.WriteLine($"  {t}");
        Console.WriteLine($"Current Balance: ${Balance:F2}");
    }
}

class PropertiesAndEncapsulation
{
    static void Main()
    {
        BankAccount account = new BankAccount("Alice Johnson", 1000);
        account.Deposit(500);
        account.Deposit(250.75);
        account.Withdraw(200);
        account.Withdraw(100.50);

        account.PrintStatement();

        // Test validation
        try
        {
            account.Withdraw(5000);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }
}
