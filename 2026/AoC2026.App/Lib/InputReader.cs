namespace AoC2026.App.Lib;

public class InputReader
{
    public static string ReadContent(string filename)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, filename);
            using StreamReader reader = new(path);
            return reader.ReadToEnd();
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
            return string.Empty;
        }
    }

    public static string[] ReadLines(string filename)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, filename);
            using StreamReader reader = new(path);

            var output = new List<string>();
            var line = reader.ReadLine();
            while (!string.IsNullOrEmpty(line))
            {
                output.Add(line);
                line = reader.ReadLine();
            }

            return [.. output];
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
            return [];
        }
    }
}
