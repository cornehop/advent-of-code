using AoC2026.App.Interfaces;
using AoC2026.App.Lib;

namespace AoC2026.App.Days;

[Puzzle(1)]
public class Day01 : IPuzzle
{
    public string[] GetResult()
    {
        var inputLines = InputReader.ReadLines("Day01-1-input.txt");

        var threeMostCommonItems = GetThreeMostCommonIds(inputLines);
        var result1 = MultiplyItems(threeMostCommonItems);

        var threeLeastCommonItems = GetThreeLeastCommonIds(inputLines);
        var result2 = MultiplyItems(threeLeastCommonItems);

        return [$"The three most common items multiplied is {result1}", $"The three least common items multiplied is {result2}"];
    }

    public static int MultiplyItems(int[] items)
    {
        var result = 1;

        foreach (var item in items)
        {
            result *= item;
        }

        return result;
    }

    public static int[] GetThreeMostCommonIds(string[] input)
    {
        var items = input.GroupBy(item => item)
                         .OrderByDescending(item => item.Count())
                         .Select(item => int.Parse(item.Key))
                         .Take(3);

        return [.. items];
    }

    public static int[] GetThreeLeastCommonIds(string[] input)
    {
        var items = input.GroupBy(item => item)
                         .OrderBy(item => item.Count())
                         .Select(item => int.Parse(item.Key))
                         .Take(3);

        return [.. items];
    }
}
