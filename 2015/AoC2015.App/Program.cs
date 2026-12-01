using AoC2015.App.Days;

while (true)
{

    Console.WriteLine("Hello, welcome to Advent of Code! The year is 2015.");
    Console.WriteLine("What day is it?");
    var day = Console.ReadLine();

    string[] result = [];

    if (day == "1")
    {
        result = new Day01().GetResult();
    }

    foreach (var line in result)
    {
        Console.WriteLine(line);
    }

    Console.ReadLine();
}
