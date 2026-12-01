namespace AdventOfCode;

/// <summary>Maps an <see cref="IDay"/> implementation to a year and day.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class DayAttribute(int year, int day) : Attribute
{
    public int Year { get; } = year;
    public int Day { get; } = day;
}
