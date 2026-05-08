using System;

class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }

    public Node(T data) { Data = data; Next = null; }
}

class SinglyLinkedList<T>
{
    private Node<T> head;
    public int Count { get; private set; }

    public void AddFirst(T data)
    {
        Node<T> node = new Node<T>(data);
        node.Next = head;
        head = node;
        Count++;
    }

    public void AddLast(T data)
    {
        Node<T> node = new Node<T>(data);
        if (head == null) { head = node; Count++; return; }
        Node<T> curr = head;
        while (curr.Next != null) curr = curr.Next;
        curr.Next = node;
        Count++;
    }

    public bool Remove(T data)
    {
        if (head == null) return false;
        if (head.Data.Equals(data)) { head = head.Next; Count--; return true; }
        Node<T> curr = head;
        while (curr.Next != null)
        {
            if (curr.Next.Data.Equals(data))
            {
                curr.Next = curr.Next.Next;
                Count--;
                return true;
            }
            curr = curr.Next;
        }
        return false;
    }

    public bool Contains(T data)
    {
        Node<T> curr = head;
        while (curr != null)
        {
            if (curr.Data.Equals(data)) return true;
            curr = curr.Next;
        }
        return false;
    }

    public void Reverse()
    {
        Node<T> prev = null, curr = head, next = null;
        while (curr != null)
        {
            next = curr.Next;
            curr.Next = prev;
            prev = curr;
            curr = next;
        }
        head = prev;
    }

    public void Print()
    {
        Node<T> curr = head;
        while (curr != null)
        {
            Console.Write($"{curr.Data}");
            if (curr.Next != null) Console.Write(" -> ");
            curr = curr.Next;
        }
        Console.WriteLine($" (Count: {Count})");
    }
}

class LinkedList
{
    static void Main()
    {
        SinglyLinkedList<int> list = new SinglyLinkedList<int>();

        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        list.AddFirst(0);
        list.AddLast(4);

        Console.Write("Initial list: ");
        list.Print();

        list.Remove(2);
        Console.Write("After removing 2: ");
        list.Print();

        Console.WriteLine($"Contains 3: {list.Contains(3)}");
        Console.WriteLine($"Contains 2: {list.Contains(2)}");

        list.Reverse();
        Console.Write("Reversed: ");
        list.Print();
    }
}
