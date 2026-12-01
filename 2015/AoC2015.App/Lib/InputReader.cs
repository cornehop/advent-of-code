namespace AoC2015.App.Lib;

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
}
