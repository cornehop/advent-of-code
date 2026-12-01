using AoC2026.App.Lib;

namespace AoC2026.Test.Lib;

public class InputReaderTests
{
    private const string TestLine = "This is a great text, the greatest text actually.";

    [Fact]
    public void ReadContent_Should_ReadContentFromATextFile()
    {
        var textFile = "InputReader-single-line.txt";
        var result = InputReader.ReadContent(textFile);

        Assert.Equal($"{TestLine}\n", result);
    }

    [Fact]
    public void ReadContent_Should_ReadContentFromATextFileWithMultipleLines()
    {
        var textFile = "InputReader-multiple-lines.txt";
        var result = InputReader.ReadContent(textFile);

        Assert.Equal($"{TestLine}\n{TestLine}\n{TestLine}\n", result);
    }

    [Fact]
    public void ReadLines_Should_ReturnAllLines()
    {
        var textFile = "InputReader-multiple-lines.txt";
        var result = InputReader.ReadLines(textFile);

        Assert.Equal(3, result.Length);
        Assert.Equal(TestLine, result[0]);
        Assert.Equal(TestLine, result[1]);
        Assert.Equal(TestLine, result[2]);
    }
}
