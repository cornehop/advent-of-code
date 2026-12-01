using AoC2015.App.Interfaces;
using AoC2015.App.Lib;

namespace AoC2015.App.Days;

public class Day01 : IPuzzle
{
    public string[] GetResult()
    {
        // Part 1
        var input = InputReader.ReadContent("Day01-1-input.txt");
        var result1 = GetResult(input);
        var result2 = GetResult(input, true);

        return [
            $"Santa will be taken to floor {result1}.",
            $"The first time Santa hits the basement is on char {result2}"
        ];
    }

    public static int GetResult(string input, bool returnCharNumberOnBasement = false)
    {
        var floor = 0;
        var charCounter = 0;

        foreach (var c in input)
        {
            if (c.Equals('('))
            {
                floor++;
            }
            else if (c.Equals(')'))
            {
                floor--;
            }

            charCounter++;
            if (returnCharNumberOnBasement && floor == -1)
            {
                return charCounter;
            }
        }

        return floor;
    }
}
