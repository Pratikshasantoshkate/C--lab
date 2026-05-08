using System;

class Stack<T>
{
    private T[] items;
    private int top;
    private int capacity;

    public Stack(int capacity = 10)
    {
        this.capacity = capacity;
        items = new T[capacity];
        top = -1;
    }

    public bool IsEmpty => top == -1;
    public bool IsFull => top == capacity - 1;
    public int Count => top + 1;

    public void Push(T item)
    {
        if (IsFull)
        {
            // Resize
            capacity *= 2;
            T[] newItems = new T[capacity];
            Array.Copy(items, newItems, items.Length);
            items = newItems;
        }
        items[++top] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack underflow.");
        return items[top--];
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack is empty.");
        return items[top];
    }

    public void Print()
    {
        Console.Write("Stack (top->bottom): ");
        for (int i = top; i >= 0; i--)
            Console.Write($"{items[i]} ");
        Console.WriteLine();
    }
}

class StackImplementation
{
    // Check balanced parentheses using stack
    static bool IsBalanced(string expr)
    {
        Stack<char> stack = new Stack<char>();
        foreach (char c in expr)
        {
            if (c == '(' || c == '[' || c == '{')
                stack.Push(c);
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.IsEmpty) return false;
                char top = stack.Pop();
                if ((c == ')' && top != '(') ||
                    (c == ']' && top != '[') ||
                    (c == '}' && top != '{'))
                    return false;
            }
        }
        return stack.IsEmpty;
    }

    static void Main()
    {
        Stack<int> stack = new Stack<int>(3);

        for (int i = 1; i <= 6; i++) stack.Push(i * 10);
        stack.Print();
        Console.WriteLine($"Count: {stack.Count}, Peek: {stack.Peek()}");

        Console.WriteLine($"Pop: {stack.Pop()}");
        Console.WriteLine($"Pop: {stack.Pop()}");
        stack.Print();

        // Balanced parentheses
        Console.WriteLine("\nBalanced Parentheses Check:");
        string[] exprs = { "(())", "([{}])", "(()", "([)]", "{[()]}" };
        foreach (string expr in exprs)
            Console.WriteLine($"  '{expr}' -> {(IsBalanced(expr) ? "Balanced" : "Not balanced")}");
    }
}
