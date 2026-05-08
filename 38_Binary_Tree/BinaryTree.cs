using System;
using System.Collections.Generic;

class TreeNode
{
    public int Value { get; set; }
    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }

    public TreeNode(int value) { Value = value; }
}

class BinarySearchTree
{
    private TreeNode root;

    public void Insert(int value)
    {
        root = InsertRec(root, value);
    }

    private TreeNode InsertRec(TreeNode node, int value)
    {
        if (node == null) return new TreeNode(value);
        if (value < node.Value) node.Left = InsertRec(node.Left, value);
        else if (value > node.Value) node.Right = InsertRec(node.Right, value);
        return node;
    }

    public bool Search(int value) => SearchRec(root, value);

    private bool SearchRec(TreeNode node, int value)
    {
        if (node == null) return false;
        if (value == node.Value) return true;
        return value < node.Value ? SearchRec(node.Left, value) : SearchRec(node.Right, value);
    }

    // Traversals
    public void InOrder()
    {
        Console.Write("InOrder (sorted): ");
        InOrderRec(root);
        Console.WriteLine();
    }

    private void InOrderRec(TreeNode node)
    {
        if (node == null) return;
        InOrderRec(node.Left);
        Console.Write($"{node.Value} ");
        InOrderRec(node.Right);
    }

    public void PreOrder()
    {
        Console.Write("PreOrder: ");
        PreOrderRec(root);
        Console.WriteLine();
    }

    private void PreOrderRec(TreeNode node)
    {
        if (node == null) return;
        Console.Write($"{node.Value} ");
        PreOrderRec(node.Left);
        PreOrderRec(node.Right);
    }

    public void LevelOrder()
    {
        Console.Write("LevelOrder (BFS): ");
        if (root == null) return;
        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            TreeNode node = queue.Dequeue();
            Console.Write($"{node.Value} ");
            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }
        Console.WriteLine();
    }

    public int Height() => HeightRec(root);
    private int HeightRec(TreeNode node) =>
        node == null ? 0 : 1 + Math.Max(HeightRec(node.Left), HeightRec(node.Right));
}

class BinaryTree
{
    static void Main()
    {
        BinarySearchTree bst = new BinarySearchTree();
        int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 25 };

        Console.WriteLine($"Inserting: {string.Join(", ", values)}");
        foreach (int v in values) bst.Insert(v);

        bst.InOrder();
        bst.PreOrder();
        bst.LevelOrder();

        Console.WriteLine($"\nHeight: {bst.Height()}");

        int[] searches = { 40, 55, 80, 100 };
        Console.WriteLine("\nSearch results:");
        foreach (int v in searches)
            Console.WriteLine($"  Search({v}): {(bst.Search(v) ? "Found" : "Not found")}");
    }
}
