using AoC2026.App.Days;

namespace AoC2026.Test.Days;

public class Day02Tests
{
    [Theory]
    [InlineData('r', 'o', 1)]
    [InlineData('r', 'y', 2)]
    [InlineData('r', 'g', 3)]
    [InlineData('r', 'b', 4)]
    [InlineData('r', 'v', 5)]
    [InlineData('r', 'r', 6)]
    [InlineData('o', 'y', 1)]
    [InlineData('o', 'g', 2)]
    [InlineData('o', 'b', 3)]
    [InlineData('o', 'v', 4)]
    [InlineData('o', 'r', 5)]
    [InlineData('o', 'o', 6)]
    [InlineData('y', 'g', 1)]
    [InlineData('y', 'b', 2)]
    [InlineData('y', 'v', 3)]
    [InlineData('y', 'r', 4)]
    [InlineData('y', 'o', 5)]
    [InlineData('y', 'y', 6)]
    [InlineData('g', 'b', 1)]
    [InlineData('g', 'v', 2)]
    [InlineData('g', 'r', 3)]
    [InlineData('g', 'o', 4)]
    [InlineData('g', 'y', 5)]
    [InlineData('g', 'g', 6)]
    [InlineData('b', 'v', 1)]
    [InlineData('b', 'r', 2)]
    [InlineData('b', 'o', 3)]
    [InlineData('b', 'y', 4)]
    [InlineData('b', 'g', 5)]
    [InlineData('b', 'b', 6)]
    [InlineData('v', 'r', 1)]
    [InlineData('v', 'o', 2)]
    [InlineData('v', 'y', 3)]
    [InlineData('v', 'g', 4)]
    [InlineData('v', 'b', 5)]
    [InlineData('v', 'v', 6)]
    public void GetDistance_Should_Return_Distance(char start, char destination, int distance)
    {
        // Act
        var result = Day02.GetDistance(start, destination);

        // Assert
        Assert.Equal(distance, result);
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    [InlineData("vvvvvv\n", 35)]
    public void GetDistanceForProgram_Should_Return_Distance(string program, int distance)
    {
        // Act
        var result = Day02.GetDistanceForProgram(program);

        // Assert
        Assert.Equal(distance, result);
    }

    [Theory]
    [InlineData("vrvbvg", "rvvvbg")]
    [InlineData("rybryb", "rrbbyy")]
    public void RearrangeInput_Returns_RearrangedProgram(string program, string expectedOutput)
    {
        // Act
        var result = Day02.RearrangeInput(program);

        // Assert
        Assert.Equal(expectedOutput, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    [InlineData("rybryb\n", 32)]
    public void GetDistanceFromRearrangedProgram_Should_Return_Distance(string program, int distance)
    {
        // Act
        var result = Day02.GetDistanceFromRearrangedProgram(program);

        // Assert
        Assert.Equal(distance, result);
    }
}
