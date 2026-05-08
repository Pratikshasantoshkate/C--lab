using System;
using System.Collections.Generic;

abstract class Employee
{
    public string Name { get; set; }
    public string Department { get; set; }

    protected Employee(string name, string dept)
    {
        Name = name;
        Department = dept;
    }

    public abstract double CalculateSalary();

    public virtual void PrintPaySlip()
    {
        Console.WriteLine($"\n--- Pay Slip ---");
        Console.WriteLine($"Name:       {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Type:       {GetType().Name}");
        Console.WriteLine($"Salary:     ${CalculateSalary():F2}");
    }
}

class FullTimeEmployee : Employee
{
    public double MonthlySalary { get; set; }

    public FullTimeEmployee(string name, string dept, double salary)
        : base(name, dept) => MonthlySalary = salary;

    public override double CalculateSalary() => MonthlySalary;
}

class PartTimeEmployee : Employee
{
    public double HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public PartTimeEmployee(string name, string dept, double rate, int hours)
        : base(name, dept) { HourlyRate = rate; HoursWorked = hours; }

    public override double CalculateSalary() => HourlyRate * HoursWorked;
}

class Contractor : Employee
{
    public double DailyRate { get; set; }
    public int DaysWorked { get; set; }
    public double AgencyFee { get; set; }

    public Contractor(string name, string dept, double rate, int days, double fee)
        : base(name, dept) { DailyRate = rate; DaysWorked = days; AgencyFee = fee; }

    public override double CalculateSalary() => DailyRate * DaysWorked - AgencyFee;

    public override void PrintPaySlip()
    {
        base.PrintPaySlip();
        Console.WriteLine($"Agency Fee: ${AgencyFee:F2}");
    }
}

class Polymorphism
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new FullTimeEmployee("Alice", "Engineering", 5000),
            new PartTimeEmployee("Bob", "Marketing", 25, 80),
            new Contractor("Charlie", "Design", 300, 15, 500),
            new FullTimeEmployee("Diana", "HR", 4200)
        };

        double totalPayroll = 0;
        foreach (Employee emp in employees)
        {
            emp.PrintPaySlip();
            totalPayroll += emp.CalculateSalary();
        }

        Console.WriteLine($"\n{'=',20}");
        Console.WriteLine($"Total Payroll: ${totalPayroll:F2}");
    }
}
