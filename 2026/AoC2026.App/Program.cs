using System.Reflection;
using AoC2026.App.Interfaces;
using AoC2026.App.Lib;

while (true)
{

    Console.WriteLine("Hello, welcome to Advent of Code! The year is 2026.");
    Console.WriteLine("What day is it?");
    var input = Console.ReadLine();

    string[] result = [];

    if (int.TryParse(input, out var day) && day is >= 1 and <= 12)
    {
        var puzzle = CreatePuzzle(day);
        result = puzzle is null
            ? [$"No solution for day {day:D2} yet."]
            : puzzle.GetResult();
    }
    else
    {
        Console.WriteLine("Please enter a day number between 1 and 12.");
    }

    foreach (var line in result)
    {
        Console.WriteLine(line);
    }

    Console.ReadLine();
}

static IPuzzle? CreatePuzzle(int day)
{
    var type = typeof(IPuzzle).Assembly.GetTypes()
        .FirstOrDefault(t => t.GetCustomAttribute<PuzzleAttribute>()?.Day == day
                             && typeof(IPuzzle).IsAssignableFrom(t));
    return type is null ? null : (IPuzzle?)Activator.CreateInstance(type);
}
