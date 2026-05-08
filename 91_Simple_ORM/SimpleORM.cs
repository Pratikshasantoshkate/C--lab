using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// ORM Attributes
[AttributeUsage(AttributeTargets.Class)]
class TableAttribute : Attribute
{
    public string Name { get; }
    public TableAttribute(string name) => Name = name;
}

[AttributeUsage(AttributeTargets.Property)]
class ColumnAttribute : Attribute
{
    public string Name { get; }
    public ColumnAttribute(string name = null) => Name = name;
}

[AttributeUsage(AttributeTargets.Property)]
class PrimaryKeyAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Property)]
class NotNullAttribute : Attribute { }

// Domain models
[Table("users")]
class User
{
    [PrimaryKey][Column("id")]
    public int Id { get; set; }

    [Column("username")][NotNull]
    public string Username { get; set; }

    [Column("email")][NotNull]
    public string Email { get; set; }

    [Column("age")]
    public int Age { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}

[Table("products")]
class Product
{
    [PrimaryKey][Column("id")]
    public int Id { get; set; }

    [Column("name")][NotNull]
    public string Name { get; set; }

    [Column("price")]
    public double Price { get; set; }

    [Column("stock")]
    public int Stock { get; set; }
}

// Simple in-memory ORM
class SimpleORM<T> where T : new()
{
    private Dictionary<int, T> store = new Dictionary<int, T>();
    private int nextId = 1;
    private PropertyInfo pkProperty;
    private string tableName;

    public SimpleORM()
    {
        var tableAttr = typeof(T).GetCustomAttribute<TableAttribute>();
        tableName = tableAttr?.Name ?? typeof(T).Name.ToLower();
        pkProperty = typeof(T).GetProperties()
            .FirstOrDefault(p => p.GetCustomAttribute<PrimaryKeyAttribute>() != null);
    }

    public T Insert(T entity)
    {
        // Validate NotNull
        foreach (var prop in typeof(T).GetProperties())
        {
            if (prop.GetCustomAttribute<NotNullAttribute>() != null)
            {
                object val = prop.GetValue(entity);
                if (val == null || (val is string s && string.IsNullOrEmpty(s)))
                    throw new InvalidOperationException($"Column '{prop.Name}' cannot be null.");
            }
        }

        pkProperty?.SetValue(entity, nextId++);
        int id = (int)pkProperty.GetValue(entity);
        store[id] = entity;
        Console.WriteLine($"  [ORM] INSERT INTO {tableName} -> id={id}");
        return entity;
    }

    public T FindById(int id)
    {
        Console.WriteLine($"  [ORM] SELECT * FROM {tableName} WHERE id={id}");
        return store.TryGetValue(id, out T entity) ? entity : default;
    }

    public List<T> FindAll()
    {
        Console.WriteLine($"  [ORM] SELECT * FROM {tableName}");
        return store.Values.ToList();
    }

    public List<T> Where(Func<T, bool> predicate)
    {
        Console.WriteLine($"  [ORM] SELECT * FROM {tableName} WHERE <condition>");
        return store.Values.Where(predicate).ToList();
    }

    public bool Update(T entity)
    {
        int id = (int)pkProperty.GetValue(entity);
        if (!store.ContainsKey(id)) return false;
        store[id] = entity;
        Console.WriteLine($"  [ORM] UPDATE {tableName} SET ... WHERE id={id}");
        return true;
    }

    public bool Delete(int id)
    {
        if (!store.ContainsKey(id)) return false;
        store.Remove(id);
        Console.WriteLine($"  [ORM] DELETE FROM {tableName} WHERE id={id}");
        return true;
    }

    public int Count() => store.Count;

    public void PrintSchema()
    {
        Console.WriteLine($"\nSchema for '{tableName}':");
        foreach (var prop in typeof(T).GetProperties())
        {
            var col = prop.GetCustomAttribute<ColumnAttribute>();
            var pk = prop.GetCustomAttribute<PrimaryKeyAttribute>() != null ? " [PK]" : "";
            var nn = prop.GetCustomAttribute<NotNullAttribute>() != null ? " [NOT NULL]" : "";
            string colName = col?.Name ?? prop.Name.ToLower();
            Console.WriteLine($"  {colName,-15} {prop.PropertyType.Name,-10}{pk}{nn}");
        }
    }
}

class SimpleORMApp
{
    static void Main()
    {
        Console.WriteLine("=== Simple ORM Demo ===");

        SimpleORM<User> userRepo = new SimpleORM<User>();
        userRepo.PrintSchema();

        Console.WriteLine("\n--- Insert Users ---");
        User alice = userRepo.Insert(new User { Username = "alice", Email = "alice@test.com", Age = 30 });
        User bob   = userRepo.Insert(new User { Username = "bob",   Email = "bob@test.com",   Age = 25 });
        User carol = userRepo.Insert(new User { Username = "carol", Email = "carol@test.com", Age = 35, IsActive = false });

        Console.WriteLine("\n--- Find All ---");
        userRepo.FindAll().ForEach(u => Console.WriteLine($"  [{u.Id}] {u.Username} | {u.Email} | Age:{u.Age} | Active:{u.IsActive}"));

        Console.WriteLine("\n--- Find By Id ---");
        User found = userRepo.FindById(2);
        Console.WriteLine($"  Found: {found?.Username}");

        Console.WriteLine("\n--- Where (active users) ---");
        userRepo.Where(u => u.IsActive).ForEach(u => Console.WriteLine($"  {u.Username}"));

        Console.WriteLine("\n--- Update ---");
        alice.Age = 31;
        userRepo.Update(alice);

        Console.WriteLine("\n--- Delete ---");
        userRepo.Delete(2);
        Console.WriteLine($"  Count after delete: {userRepo.Count()}");

        // Validation test
        Console.WriteLine("\n--- Validation (null check) ---");
        try { userRepo.Insert(new User { Username = "", Email = "test@test.com" }); }
        catch (InvalidOperationException ex) { Console.WriteLine($"  Error: {ex.Message}"); }
    }
}
