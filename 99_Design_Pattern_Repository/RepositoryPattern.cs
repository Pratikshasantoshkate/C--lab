using System;
using System.Collections.Generic;
using System.Linq;

// Domain entity
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;

    public override string ToString() =>
        $"[{Id:D3}] {Name,-20} | {Department,-12} | ${Salary,8:F2} | Hired: {HireDate:yyyy-MM-dd} | Active: {IsActive}";
}

// Generic repository interface
interface IRepository<T, TKey>
{
    T GetById(TKey id);
    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Func<T, bool> predicate);
    void Add(T entity);
    void Update(T entity);
    void Delete(TKey id);
    int Count();
    bool Exists(TKey id);
}

// In-memory generic repository
class InMemoryRepository<T, TKey> : IRepository<T, TKey>
{
    protected Dictionary<TKey, T> store = new Dictionary<TKey, T>();
    protected Func<T, TKey> keySelector;

    public InMemoryRepository(Func<T, TKey> keySelector) => this.keySelector = keySelector;

    public T GetById(TKey id) => store.TryGetValue(id, out T entity) ? entity : default;
    public IEnumerable<T> GetAll() => store.Values.ToList();
    public IEnumerable<T> Find(Func<T, bool> predicate) => store.Values.Where(predicate);
    public void Add(T entity) => store[keySelector(entity)] = entity;
    public void Update(T entity) => store[keySelector(entity)] = entity;
    public void Delete(TKey id) => store.Remove(id);
    public int Count() => store.Count;
    public bool Exists(TKey id) => store.ContainsKey(id);
}

// Specialized employee repository
interface IEmployeeRepository : IRepository<Employee, int>
{
    IEnumerable<Employee> GetByDepartment(string department);
    IEnumerable<Employee> GetHighEarners(double minSalary);
    double GetAverageSalary(string department = null);
    Employee GetTopEarner();
    void GiveRaise(string department, double percentage);
}

class EmployeeRepository : InMemoryRepository<Employee, int>, IEmployeeRepository
{
    private int nextId = 1;

    public EmployeeRepository() : base(e => e.Id) { }

    public void AddEmployee(string name, string dept, double salary, DateTime? hireDate = null)
    {
        Add(new Employee
        {
            Id = nextId++,
            Name = name,
            Department = dept,
            Salary = salary,
            HireDate = hireDate ?? DateTime.Today
        });
    }

    public IEnumerable<Employee> GetByDepartment(string department) =>
        Find(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase) && e.IsActive);

    public IEnumerable<Employee> GetHighEarners(double minSalary) =>
        Find(e => e.Salary >= minSalary && e.IsActive).OrderByDescending(e => e.Salary);

    public double GetAverageSalary(string department = null)
    {
        var employees = department == null
            ? GetAll().Where(e => e.IsActive)
            : GetByDepartment(department);
        var list = employees.ToList();
        return list.Count > 0 ? list.Average(e => e.Salary) : 0;
    }

    public Employee GetTopEarner() =>
        GetAll().Where(e => e.IsActive).OrderByDescending(e => e.Salary).FirstOrDefault();

    public void GiveRaise(string department, double percentage)
    {
        foreach (Employee emp in GetByDepartment(department).ToList())
        {
            emp.Salary *= (1 + percentage / 100);
            Update(emp);
        }
        Console.WriteLine($"  [Repo] Gave {percentage}% raise to {department} department.");
    }
}

// Unit of Work pattern
class UnitOfWork
{
    public EmployeeRepository Employees { get; } = new EmployeeRepository();

    public void Commit() => Console.WriteLine("  [UoW] Changes committed.");
    public void Rollback() => Console.WriteLine("  [UoW] Changes rolled back.");
}

class RepositoryPatternApp
{
    static void Main()
    {
        Console.WriteLine("=== Repository Pattern Demo ===\n");

        UnitOfWork uow = new UnitOfWork();
        EmployeeRepository repo = uow.Employees;

        // Seed data
        repo.AddEmployee("Alice Johnson",  "Engineering", 95000, new DateTime(2020, 3, 15));
        repo.AddEmployee("Bob Smith",      "Engineering", 85000, new DateTime(2021, 6, 1));
        repo.AddEmployee("Carol Davis",    "Marketing",   72000, new DateTime(2019, 11, 20));
        repo.AddEmployee("David Wilson",   "Engineering", 105000, new DateTime(2018, 1, 10));
        repo.AddEmployee("Eve Martinez",   "HR",          65000, new DateTime(2022, 4, 5));
        repo.AddEmployee("Frank Brown",    "Marketing",   78000, new DateTime(2020, 8, 22));
        repo.AddEmployee("Grace Lee",      "Engineering", 92000, new DateTime(2021, 2, 14));

        // Get all
        Console.WriteLine("All Employees:");
        repo.GetAll().ToList().ForEach(e => Console.WriteLine($"  {e}"));

        // Get by department
        Console.WriteLine("\nEngineering Department:");
        repo.GetByDepartment("Engineering").ToList().ForEach(e => Console.WriteLine($"  {e}"));

        // High earners
        Console.WriteLine("\nHigh Earners (>$90k):");
        repo.GetHighEarners(90000).ToList().ForEach(e => Console.WriteLine($"  {e}"));

        // Statistics
        Console.WriteLine($"\nAverage Salary (all): ${repo.GetAverageSalary():F2}");
        Console.WriteLine($"Average Salary (Engineering): ${repo.GetAverageSalary("Engineering"):F2}");
        Console.WriteLine($"Top Earner: {repo.GetTopEarner()?.Name}");

        // Give raise
        Console.WriteLine("\nGiving 10% raise to Marketing:");
        repo.GiveRaise("Marketing", 10);
        repo.GetByDepartment("Marketing").ToList().ForEach(e => Console.WriteLine($"  {e}"));

        // Update and delete
        Console.WriteLine("\nDeactivating employee #5:");
        Employee emp = repo.GetById(5);
        emp.IsActive = false;
        repo.Update(emp);
        Console.WriteLine($"  Employee count: {repo.Count()}, Active: {repo.Find(e => e.IsActive).Count()}");

        uow.Commit();
    }
}
