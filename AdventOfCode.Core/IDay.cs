namespace AdventOfCode;

/// <summary>
/// A solution for a single Advent of Code day. Implementations must also carry a
/// <see cref="DayAttribute"/> so the runner can discover them.
/// </summary>
public interface IDay
{
    Answer Part1(string input);
    Answer Part2(string input);
}
