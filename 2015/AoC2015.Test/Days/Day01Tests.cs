using AoC2015.App.Days;

namespace AoC2015.Test.Days;

public class Day01Tests
{
    [Theory]
    [InlineData("(())", 0)]
    [InlineData("()()", 0)]
    [InlineData("(((", 3)]
    [InlineData("(()(()(", 3)]
    [InlineData("))(((((", 3)]
    [InlineData("())", -1)]
    [InlineData("))(", -1)]
    [InlineData(")))", -3)]
    [InlineData(")())())", -3)]
    public void GetResult_Should_ReturnTheCorrectFloorNumber_WhenReturnCharNumberOnBasement_IsFalse(string input, int expectedOutput)
    {
        var result = Day01.GetResult(input, false);
        Assert.Equal(expectedOutput, result);
    }

    [Theory]
    [InlineData("())", 3)]
    [InlineData(")", 1)]
    public void GetResult_Should_ReturnTheCorrectCharNumber_WhenReturnCharNumberOnBasement_IsTrue(string input, int expectedOutput)
    {
        var result = Day01.GetResult(input, true);
        Assert.Equal(expectedOutput, result);
    }
}
