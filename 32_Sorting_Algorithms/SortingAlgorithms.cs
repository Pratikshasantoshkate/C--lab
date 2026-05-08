using System;

class SortingAlgorithms
{
    static void PrintArray(int[] arr, string label)
    {
        Console.Write($"{label}: ");
        Console.WriteLine(string.Join(", ", arr));
    }

    static int[] BubbleSort(int[] arr)
    {
        int[] a = (int[])arr.Clone();
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < n - i - 1; j++)
                if (a[j] > a[j + 1])
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
        return a;
    }

    static int[] SelectionSort(int[] arr)
    {
        int[] a = (int[])arr.Clone();
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
                if (a[j] < a[minIdx]) minIdx = j;
            (a[i], a[minIdx]) = (a[minIdx], a[i]);
        }
        return a;
    }

    static int[] InsertionSort(int[] arr)
    {
        int[] a = (int[])arr.Clone();
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
        return a;
    }

    static int[] MergeSort(int[] arr)
    {
        if (arr.Length <= 1) return arr;
        int mid = arr.Length / 2;
        int[] left = MergeSort(arr[..mid]);
        int[] right = MergeSort(arr[mid..]);
        return Merge(left, right);
    }

    static int[] Merge(int[] left, int[] right)
    {
        int[] result = new int[left.Length + right.Length];
        int i = 0, j = 0, k = 0;
        while (i < left.Length && j < right.Length)
            result[k++] = left[i] <= right[j] ? left[i++] : right[j++];
        while (i < left.Length) result[k++] = left[i++];
        while (j < right.Length) result[k++] = right[j++];
        return result;
    }

    static void Main()
    {
        int[] original = { 64, 34, 25, 12, 22, 11, 90, 45, 3, 78 };
        PrintArray(original, "Original    ");

        PrintArray(BubbleSort(original),    "Bubble Sort ");
        PrintArray(SelectionSort(original), "Selection   ");
        PrintArray(InsertionSort(original), "Insertion   ");
        PrintArray(MergeSort(original),     "Merge Sort  ");
    }
}
