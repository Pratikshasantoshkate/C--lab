using System;
using System.Buffers;

class SpanAndMemory
{
    // Parse integers from a span without allocations
    static int ParseInt(ReadOnlySpan<char> span)
    {
        int result = 0;
        bool negative = false;
        int start = 0;

        if (span[0] == '-') { negative = true; start = 1; }

        for (int i = start; i < span.Length; i++)
            result = result * 10 + (span[i] - '0');

        return negative ? -result : result;
    }

    // Split without allocating strings
    static void SplitAndProcess(ReadOnlySpan<char> input, char delimiter)
    {
        Console.WriteLine($"Splitting '{input.ToString()}' by '{delimiter}':");
        int start = 0;
        for (int i = 0; i <= input.Length; i++)
        {
            if (i == input.Length || input[i] == delimiter)
            {
                ReadOnlySpan<char> token = input[start..i];
                Console.WriteLine($"  Token: '{token.ToString()}'");
                start = i + 1;
            }
        }
    }

    // Reverse in-place using Span
    static void ReverseInPlace(Span<int> span)
    {
        int left = 0, right = span.Length - 1;
        while (left < right)
        {
            (span[left], span[right]) = (span[right], span[left]);
            left++; right--;
        }
    }

    static void Main()
    {
        // Span over array slice (no allocation)
        int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Span<int> span = array.AsSpan();
        Span<int> middle = span[2..8]; // slice [3,4,5,6,7,8]

        Console.WriteLine($"Full array: [{string.Join(", ", array)}]");
        Console.WriteLine($"Middle slice: [{string.Join(", ", middle.ToArray())}]");

        // Modify through span
        for (int i = 0; i < middle.Length; i++)
            middle[i] *= 2;
        Console.WriteLine($"After doubling middle: [{string.Join(", ", array)}]");

        // Reverse in-place
        ReverseInPlace(span);
        Console.WriteLine($"Reversed: [{string.Join(", ", array)}]");

        // String span (no allocation)
        string text = "Hello, World!";
        ReadOnlySpan<char> strSpan = text.AsSpan();
        ReadOnlySpan<char> hello = strSpan[..5];
        ReadOnlySpan<char> world = strSpan[7..12];
        Console.WriteLine($"\nString slices: '{hello.ToString()}' and '{world.ToString()}'");

        // Parse without allocation
        ReadOnlySpan<char> numStr = "12345".AsSpan();
        int parsed = ParseInt(numStr);
        Console.WriteLine($"Parsed '{numStr.ToString()}' = {parsed}");

        // Split
        SplitAndProcess("one,two,three,four".AsSpan(), ',');

        // ArrayPool (reusable buffers)
        Console.WriteLine("\nArrayPool demo:");
        int[] buffer = ArrayPool<int>.Shared.Rent(100);
        try
        {
            Console.WriteLine($"Rented buffer of length: {buffer.Length}");
            for (int i = 0; i < 10; i++) buffer[i] = i * i;
            Console.WriteLine($"First 10: [{string.Join(", ", buffer[..10])}]");
        }
        finally
        {
            ArrayPool<int>.Shared.Return(buffer);
            Console.WriteLine("Buffer returned to pool.");
        }
    }
}
