using AoC2026.App.Days;
using AoC2026.App.Lib;

namespace AoC2026.Test.Days;

public class Day01Tests
{
    [Fact]
    public void GetThreeMostCommonIds_Returns_TheMostCommonIds()
    {
        // Arrange
        var file = "Day01TestInput.txt";
        var input = InputReader.ReadLines(file);

        // Act
        var result = Day01.GetThreeMostCommonIds(input);

        // Assert
        Assert.Equal(3, result.Length);
        Assert.Contains(76, result);
        Assert.Contains(57, result);
        Assert.Contains(43, result);
    }

    [Fact]
    public void GetThreeLeastCommonIds_Returns_TheLeastCommonIds()
    {
        // Arrange
        var file = "Day01TestInput.txt";
        var input = InputReader.ReadLines(file);

        // Act
        var result = Day01.GetThreeLeastCommonIds(input);

        // Assert
        Assert.Equal(3, result.Length);
        Assert.Contains(45, result);
        Assert.Contains(78, result);
        Assert.Contains(55, result);
    }

    [Fact]
    public void MultiplyItems_Returns_CorrectValue()
    {
        // Arrange
        var mostCommonTestItems = new[] { 76, 57, 43 };

        // Act
        var result = Day01.MultiplyItems(mostCommonTestItems);

        // Assert
        Assert.Equal(186276, result);
    }

    [Fact]
    public void MultiplyItems_Returns_CorrectValue_2()
    {
        // Arrange
        var mostCommonTestItems = new[] { 45, 78, 55 };

        // Act
        var result = Day01.MultiplyItems(mostCommonTestItems);

        // Assert
        Assert.Equal(193050, result);
    }
}
