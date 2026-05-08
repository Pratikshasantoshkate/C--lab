using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

class ChannelsPipeline
{
    // Producer
    static async Task ProduceAsync(ChannelWriter<int> writer, int count)
    {
        for (int i = 1; i <= count; i++)
        {
            await Task.Delay(50);
            Console.WriteLine($"  [Producer] Producing: {i}");
            await writer.WriteAsync(i);
        }
        writer.Complete();
        Console.WriteLine("  [Producer] Done.");
    }

    // Consumer
    static async Task ConsumeAsync(ChannelReader<int> reader, string name)
    {
        await foreach (int item in reader.ReadAllAsync())
        {
            await Task.Delay(80);
            Console.WriteLine($"  [{name}] Consumed: {item} -> {item * item}");
        }
        Console.WriteLine($"  [{name}] Done.");
    }

    // Pipeline stage: transform
    static async Task TransformAsync(ChannelReader<int> input, ChannelWriter<string> output)
    {
        await foreach (int item in input.ReadAllAsync())
        {
            string transformed = $"item_{item * 2}";
            Console.WriteLine($"  [Transform] {item} -> {transformed}");
            await output.WriteAsync(transformed);
        }
        output.Complete();
    }

    // Pipeline stage: filter
    static async Task FilterAsync(ChannelReader<int> input, ChannelWriter<int> output)
    {
        await foreach (int item in input.ReadAllAsync())
        {
            if (item % 2 == 0)
            {
                Console.WriteLine($"  [Filter] Passing even: {item}");
                await output.WriteAsync(item);
            }
            else
            {
                Console.WriteLine($"  [Filter] Dropping odd: {item}");
            }
        }
        output.Complete();
    }

    static async Task Main()
    {
        Console.WriteLine("=== Basic Channel (Producer/Consumer) ===\n");

        Channel<int> channel = Channel.CreateBounded<int>(3); // Buffer of 3

        Task producer = ProduceAsync(channel.Writer, 6);
        Task consumer = ConsumeAsync(channel.Reader, "Consumer");

        await Task.WhenAll(producer, consumer);

        Console.WriteLine("\n=== Pipeline (Filter -> Transform -> Consume) ===\n");

        Channel<int> source = Channel.CreateUnbounded<int>();
        Channel<int> filtered = Channel.CreateUnbounded<int>();
        Channel<string> transformed = Channel.CreateUnbounded<string>();

        // Start pipeline stages
        Task sourceTask = Task.Run(async () =>
        {
            for (int i = 1; i <= 8; i++)
            {
                Console.WriteLine($"  [Source] Emitting: {i}");
                await source.Writer.WriteAsync(i);
                await Task.Delay(30);
            }
            source.Writer.Complete();
        });

        Task filterTask = FilterAsync(source.Reader, filtered.Writer);
        Task transformTask = TransformAsync(filtered.Reader, transformed.Writer);
        Task sinkTask = Task.Run(async () =>
        {
            await foreach (string item in transformed.Reader.ReadAllAsync())
                Console.WriteLine($"  [Sink] Final: {item}");
        });

        await Task.WhenAll(sourceTask, filterTask, transformTask, sinkTask);
        Console.WriteLine("\nPipeline complete!");
    }
}
