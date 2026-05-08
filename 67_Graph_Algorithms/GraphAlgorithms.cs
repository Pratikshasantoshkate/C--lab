using System;
using System.Collections.Generic;
using System.Linq;

class Graph
{
    private int vertices;
    private Dictionary<int, List<(int neighbor, int weight)>> adj;

    public Graph(int v)
    {
        vertices = v;
        adj = new Dictionary<int, List<(int, int)>>();
        for (int i = 0; i < v; i++)
            adj[i] = new List<(int, int)>();
    }

    public void AddEdge(int u, int v, int weight = 1, bool directed = false)
    {
        adj[u].Add((v, weight));
        if (!directed) adj[v].Add((u, weight));
    }

    // BFS
    public List<int> BFS(int start)
    {
        bool[] visited = new bool[vertices];
        Queue<int> queue = new Queue<int>();
        List<int> result = new List<int>();

        visited[start] = true;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            result.Add(node);
            foreach (var (neighbor, _) in adj[node])
                if (!visited[neighbor]) { visited[neighbor] = true; queue.Enqueue(neighbor); }
        }
        return result;
    }

    // DFS
    public List<int> DFS(int start)
    {
        bool[] visited = new bool[vertices];
        List<int> result = new List<int>();
        DFSHelper(start, visited, result);
        return result;
    }

    private void DFSHelper(int node, bool[] visited, List<int> result)
    {
        visited[node] = true;
        result.Add(node);
        foreach (var (neighbor, _) in adj[node])
            if (!visited[neighbor]) DFSHelper(neighbor, visited, result);
    }

    // Dijkstra's shortest path
    public int[] Dijkstra(int source)
    {
        int[] dist = new int[vertices];
        bool[] visited = new bool[vertices];
        Array.Fill(dist, int.MaxValue);
        dist[source] = 0;

        var pq = new SortedSet<(int dist, int node)> { (0, source) };

        while (pq.Count > 0)
        {
            var (d, u) = pq.Min;
            pq.Remove(pq.Min);
            if (visited[u]) continue;
            visited[u] = true;

            foreach (var (v, w) in adj[u])
            {
                if (dist[u] + w < dist[v])
                {
                    pq.Remove((dist[v], v));
                    dist[v] = dist[u] + w;
                    pq.Add((dist[v], v));
                }
            }
        }
        return dist;
    }

    // Detect cycle (undirected)
    public bool HasCycle()
    {
        bool[] visited = new bool[vertices];
        for (int i = 0; i < vertices; i++)
            if (!visited[i] && CycleHelper(i, visited, -1)) return true;
        return false;
    }

    private bool CycleHelper(int node, bool[] visited, int parent)
    {
        visited[node] = true;
        foreach (var (neighbor, _) in adj[node])
        {
            if (!visited[neighbor]) { if (CycleHelper(neighbor, visited, node)) return true; }
            else if (neighbor != parent) return true;
        }
        return false;
    }
}

class GraphAlgorithms
{
    static void Main()
    {
        Graph g = new Graph(6);
        g.AddEdge(0, 1, 4);
        g.AddEdge(0, 2, 2);
        g.AddEdge(1, 3, 5);
        g.AddEdge(2, 3, 1);
        g.AddEdge(2, 4, 3);
        g.AddEdge(3, 5, 2);
        g.AddEdge(4, 5, 4);

        Console.WriteLine($"BFS from 0: {string.Join(" -> ", g.BFS(0))}");
        Console.WriteLine($"DFS from 0: {string.Join(" -> ", g.DFS(0))}");

        int[] dist = g.Dijkstra(0);
        Console.WriteLine("\nDijkstra shortest paths from node 0:");
        for (int i = 0; i < dist.Length; i++)
            Console.WriteLine($"  0 -> {i}: {(dist[i] == int.MaxValue ? "∞" : dist[i].ToString())}");

        Console.WriteLine($"\nHas cycle: {g.HasCycle()}");

        // Tree (no cycle)
        Graph tree = new Graph(4);
        tree.AddEdge(0, 1);
        tree.AddEdge(1, 2);
        tree.AddEdge(2, 3);
        Console.WriteLine($"Tree has cycle: {tree.HasCycle()}");
    }
}
