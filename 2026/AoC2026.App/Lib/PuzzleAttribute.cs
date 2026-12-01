namespace AoC2026.App.Lib;

[AttributeUsage(AttributeTargets.Class)]
public sealed class PuzzleAttribute(int day) : Attribute
{
    public int Day { get; } = day;
}
