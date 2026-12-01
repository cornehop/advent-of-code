using AoC2015.App.Lib;

namespace AoC2015.Test.Lib;

public class InputReaderTests
{
    private const string TestLine = "This is a great text, the greatest text actually.\n";

    [Fact]
    public void ReadContent_Should_ReadContentFromATextFile()
    {
        var textFile = "InputReader-single-line.txt";
        var result = InputReader.ReadContent(textFile);

        Assert.Equal(TestLine, result);
    }

    [Fact]
    public void ReadContent_Should_ReadContentFromATextFileWithMultipleLines()
    {
        var textFile = "InputReader-multiple-lines.txt";
        var result = InputReader.ReadContent(textFile);

        Assert.Equal($"{TestLine}{TestLine}{TestLine}", result);
    }
}
