using System;
using System.Collections.Generic;

class TrieNode
{
    public Dictionary<char, TrieNode> Children { get; } = new Dictionary<char, TrieNode>();
    public bool IsEndOfWord { get; set; }
    public int Count { get; set; } // How many words pass through this node
}

class Trie
{
    private TrieNode root = new TrieNode();

    public void Insert(string word)
    {
        TrieNode node = root;
        foreach (char c in word)
        {
            if (!node.Children.ContainsKey(c))
                node.Children[c] = new TrieNode();
            node = node.Children[c];
            node.Count++;
        }
        node.IsEndOfWord = true;
    }

    public bool Search(string word)
    {
        TrieNode node = root;
        foreach (char c in word)
        {
            if (!node.Children.ContainsKey(c)) return false;
            node = node.Children[c];
        }
        return node.IsEndOfWord;
    }

    public bool StartsWith(string prefix)
    {
        TrieNode node = root;
        foreach (char c in prefix)
        {
            if (!node.Children.ContainsKey(c)) return false;
            node = node.Children[c];
        }
        return true;
    }

    public List<string> GetWordsWithPrefix(string prefix)
    {
        List<string> results = new List<string>();
        TrieNode node = root;

        foreach (char c in prefix)
        {
            if (!node.Children.ContainsKey(c)) return results;
            node = node.Children[c];
        }

        DFS(node, prefix, results);
        return results;
    }

    private void DFS(TrieNode node, string current, List<string> results)
    {
        if (node.IsEndOfWord) results.Add(current);
        foreach (var (c, child) in node.Children)
            DFS(child, current + c, results);
    }

    public bool Delete(string word)
    {
        return DeleteHelper(root, word, 0);
    }

    private bool DeleteHelper(TrieNode node, string word, int depth)
    {
        if (depth == word.Length)
        {
            if (!node.IsEndOfWord) return false;
            node.IsEndOfWord = false;
            return node.Children.Count == 0;
        }

        char c = word[depth];
        if (!node.Children.ContainsKey(c)) return false;

        bool shouldDelete = DeleteHelper(node.Children[c], word, depth + 1);
        if (shouldDelete)
        {
            node.Children.Remove(c);
            return !node.IsEndOfWord && node.Children.Count == 0;
        }
        return false;
    }
}

class TrieDataStructure
{
    static void Main()
    {
        Trie trie = new Trie();

        string[] words = { "apple", "app", "application", "apply", "apt", "banana", "band", "bandana", "can", "candy" };
        Console.WriteLine("Inserting words:");
        foreach (string w in words)
        {
            trie.Insert(w);
            Console.Write($"  {w}");
        }

        Console.WriteLine("\n\nSearch:");
        string[] searches = { "app", "apple", "ap", "banana", "ban", "xyz" };
        foreach (string s in searches)
            Console.WriteLine($"  Search('{s}'): {trie.Search(s)}");

        Console.WriteLine("\nStartsWith:");
        string[] prefixes = { "app", "ban", "xyz", "can" };
        foreach (string p in prefixes)
            Console.WriteLine($"  StartsWith('{p}'): {trie.StartsWith(p)}");

        Console.WriteLine("\nAutocomplete:");
        string[] autoComplete = { "app", "ban", "c" };
        foreach (string prefix in autoComplete)
        {
            List<string> suggestions = trie.GetWordsWithPrefix(prefix);
            Console.WriteLine($"  '{prefix}' -> [{string.Join(", ", suggestions)}]");
        }

        Console.WriteLine("\nDelete 'app':");
        trie.Delete("app");
        Console.WriteLine($"  Search('app'): {trie.Search("app")}");
        Console.WriteLine($"  Search('apple'): {trie.Search("apple")}");
        Console.WriteLine($"  Autocomplete 'app': [{string.Join(", ", trie.GetWordsWithPrefix("app"))}]");
    }
}
