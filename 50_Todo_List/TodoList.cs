using System;
using System.Collections.Generic;
using System.Linq;

class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Priority { get; set; }

    public override string ToString()
    {
        string status = IsCompleted ? "[✓]" : "[ ]";
        return $"{status} [{Id:D3}] [{Priority,-6}] {Title}";
    }
}

class TodoList
{
    private List<TodoItem> items = new List<TodoItem>();
    private int nextId = 1;

    public void Add(string title, string description = "", string priority = "Normal")
    {
        items.Add(new TodoItem
        {
            Id = nextId++,
            Title = title,
            Description = description,
            IsCompleted = false,
            CreatedAt = DateTime.Now,
            Priority = priority
        });
        Console.WriteLine($"Added: '{title}'");
    }

    public bool Complete(int id)
    {
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null) return false;
        item.IsCompleted = true;
        Console.WriteLine($"Completed: '{item.Title}'");
        return true;
    }

    public bool Delete(int id)
    {
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null) return false;
        items.Remove(item);
        Console.WriteLine($"Deleted: '{item.Title}'");
        return true;
    }

    public void PrintAll()
    {
        Console.WriteLine("\n=== Todo List ===");
        if (items.Count == 0) { Console.WriteLine("No items."); return; }

        var pending = items.Where(i => !i.IsCompleted).OrderBy(i => i.Priority).ToList();
        var completed = items.Where(i => i.IsCompleted).ToList();

        Console.WriteLine("\nPending:");
        if (pending.Count == 0) Console.WriteLine("  None");
        else pending.ForEach(i => Console.WriteLine($"  {i}"));

        Console.WriteLine("\nCompleted:");
        if (completed.Count == 0) Console.WriteLine("  None");
        else completed.ForEach(i => Console.WriteLine($"  {i}"));

        Console.WriteLine($"\nTotal: {items.Count} | Pending: {pending.Count} | Done: {completed.Count}");
    }
}

class TodoListApp
{
    static void Main()
    {
        TodoList todo = new TodoList();

        todo.Add("Buy groceries", "Milk, eggs, bread", "High");
        todo.Add("Read C# book", "Chapter 5-7", "Normal");
        todo.Add("Exercise", "30 min cardio", "High");
        todo.Add("Call dentist", "Schedule appointment", "Low");
        todo.Add("Fix bug #42", "NullReferenceException in login", "High");

        todo.PrintAll();

        Console.WriteLine("\n--- Completing tasks ---");
        todo.Complete(1);
        todo.Complete(3);

        Console.WriteLine("\n--- Deleting a task ---");
        todo.Delete(4);

        todo.PrintAll();
    }
}
