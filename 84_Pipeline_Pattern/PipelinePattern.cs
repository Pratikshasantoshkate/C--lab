using System;
using System.Collections.Generic;

// Pipeline step interface
interface IPipelineStep<T>
{
    T Process(T input);
}

// Generic pipeline
class Pipeline<T>
{
    private List<IPipelineStep<T>> steps = new List<IPipelineStep<T>>();

    public Pipeline<T> AddStep(IPipelineStep<T> step)
    {
        steps.Add(step);
        return this;
    }

    public T Execute(T input)
    {
        T result = input;
        foreach (var step in steps)
        {
            Console.WriteLine($"  [{step.GetType().Name}] Input: '{result}'");
            result = step.Process(result);
        }
        return result;
    }
}

// String processing steps
class TrimStep : IPipelineStep<string>
{
    public string Process(string input) => input.Trim();
}

class ToLowerStep : IPipelineStep<string>
{
    public string Process(string input) => input.ToLower();
}

class RemoveSpecialCharsStep : IPipelineStep<string>
{
    public string Process(string input)
    {
        var result = new System.Text.StringBuilder();
        foreach (char c in input)
            if (char.IsLetterOrDigit(c) || c == ' ') result.Append(c);
        return result.ToString();
    }
}

class ReplaceSpacesStep : IPipelineStep<string>
{
    private char replacement;
    public ReplaceSpacesStep(char replacement = '-') => this.replacement = replacement;
    public string Process(string input) => input.Replace(' ', replacement);
}

class TruncateStep : IPipelineStep<string>
{
    private int maxLength;
    public TruncateStep(int maxLength) => this.maxLength = maxLength;
    public string Process(string input) =>
        input.Length > maxLength ? input[..maxLength] : input;
}

// Number processing steps
class DoubleStep : IPipelineStep<int>
{
    public int Process(int input) => input * 2;
}

class AddTenStep : IPipelineStep<int>
{
    public int Process(int input) => input + 10;
}

class ClampStep : IPipelineStep<int>
{
    private int min, max;
    public ClampStep(int min, int max) { this.min = min; this.max = max; }
    public int Process(int input) => Math.Clamp(input, min, max);
}

class SquareStep : IPipelineStep<int>
{
    public int Process(int input) => input * input;
}

class PipelinePattern
{
    static void Main()
    {
        // String pipeline (slug generator)
        Console.WriteLine("=== String Pipeline (Slug Generator) ===\n");
        Pipeline<string> slugPipeline = new Pipeline<string>()
            .AddStep(new TrimStep())
            .AddStep(new ToLowerStep())
            .AddStep(new RemoveSpecialCharsStep())
            .AddStep(new ReplaceSpacesStep('-'))
            .AddStep(new TruncateStep(30));

        string[] titles = {
            "  Hello World!  ",
            "C# Programming: A Complete Guide!!!",
            "  Top 10 Tips & Tricks for Developers  "
        };

        foreach (string title in titles)
        {
            Console.WriteLine($"\nInput: '{title}'");
            string slug = slugPipeline.Execute(title);
            Console.WriteLine($"Slug:  '{slug}'");
        }

        // Number pipeline
        Console.WriteLine("\n=== Number Pipeline ===\n");
        Pipeline<int> numPipeline = new Pipeline<int>()
            .AddStep(new DoubleStep())
            .AddStep(new AddTenStep())
            .AddStep(new ClampStep(0, 50));

        int[] numbers = { 5, 15, 25, -3 };
        foreach (int n in numbers)
        {
            Console.WriteLine($"\nInput: {n}");
            int result = numPipeline.Execute(n);
            Console.WriteLine($"Result: {result}");
        }
    }
}
