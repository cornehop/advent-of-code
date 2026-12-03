using AoC2026.App.Interfaces;
using AoC2026.App.Lib;

namespace AoC2026.App.Days;

[Puzzle(2)]
public class Day02 : IPuzzle
{
    public string[] GetResult()
    {
        var input = InputReader.ReadContent("Day02-1-input.txt").Trim();
        var result1 = GetDistanceForProgram(input);
        var result2 = GetDistanceFromRearrangedProgram(input);

        return [$"The robot travel distance is {result1}", $"The maximum travel distance is {result2}"];
    }

    public static int GetDistanceForProgram(string input)
    {
        var distance = 0;
        var position = 'r';
        var chars = input.ToCharArray();

        foreach (var c in chars)
        {
            distance += GetDistance(position, c);
            position = c;
        }

        return distance;
    }

    public static int GetDistance(char start, char destination)
    {
        var indexFrom = Destinations.IndexOf(start);
        var indexTo = Destinations.IndexOf(destination);

        if (indexFrom == indexTo)
            return 6;

        return indexFrom < indexTo ? indexTo - indexFrom : (6 - (indexFrom - indexTo));
    }

    public static int GetDistanceFromRearrangedProgram(string input)
    {
        var rearrangedInput = RearrangeInput(input);
        return GetDistanceForProgram(rearrangedInput);
    }

    public static string RearrangeInput(string input)
    {
        var chars = input.Trim().ToCharArray();
        var sorted = chars.OrderBy(GetCharIndex).ToArray();
        return new string(sorted);
    }

    private static int GetCharIndex(char current)
    {
        return current switch
        {
            'r' => 1,
            'v' => 2,
            'b' => 3,
            'g' => 4,
            'y' => 5,
            'o' => 6,
            _ => 999,
        };
    }

    private static readonly char[] Destinations = [ 'r', 'o', 'y', 'g', 'b', 'v' ];
}
