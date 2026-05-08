using System;

class SearchingAlgorithms
{
    // Linear Search
    static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == target) return i;
        return -1;
    }

    // Binary Search (iterative)
    static int BinarySearch(int[] arr, int target)
    {
        int left = 0, right = arr.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (arr[mid] == target) return mid;
            if (arr[mid] < target) left = mid + 1;
            else right = mid - 1;
        }
        return -1;
    }

    // Binary Search (recursive)
    static int BinarySearchRecursive(int[] arr, int target, int left, int right)
    {
        if (left > right) return -1;
        int mid = left + (right - left) / 2;
        if (arr[mid] == target) return mid;
        if (arr[mid] < target) return BinarySearchRecursive(arr, target, mid + 1, right);
        return BinarySearchRecursive(arr, target, left, mid - 1);
    }

    // Jump Search
    static int JumpSearch(int[] arr, int target)
    {
        int n = arr.Length;
        int step = (int)Math.Sqrt(n);
        int prev = 0;

        while (arr[Math.Min(step, n) - 1] < target)
        {
            prev = step;
            step += (int)Math.Sqrt(n);
            if (prev >= n) return -1;
        }

        while (arr[prev] < target)
        {
            prev++;
            if (prev == Math.Min(step, n)) return -1;
        }

        return arr[prev] == target ? prev : -1;
    }

    static void Main()
    {
        int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 72, 91 };
        int[] targets = { 23, 1, 91, 50 };

        Console.WriteLine($"Array: [{string.Join(", ", sorted)}]");
        Console.WriteLine();

        foreach (int target in targets)
        {
            int li = LinearSearch(sorted, target);
            int bi = BinarySearch(sorted, target);
            int bri = BinarySearchRecursive(sorted, target, 0, sorted.Length - 1);
            int ji = JumpSearch(sorted, target);

            Console.WriteLine($"Searching for {target}:");
            Console.WriteLine($"  Linear Search:            index {(li == -1 ? "not found" : li.ToString())}");
            Console.WriteLine($"  Binary Search (iter):     index {(bi == -1 ? "not found" : bi.ToString())}");
            Console.WriteLine($"  Binary Search (recur):    index {(bri == -1 ? "not found" : bri.ToString())}");
            Console.WriteLine($"  Jump Search:              index {(ji == -1 ? "not found" : ji.ToString())}");
            Console.WriteLine();
        }
    }
}
