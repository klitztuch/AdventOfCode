using AdventOfCode;

namespace Year2025.Day1;

[Day(2025, 1)]
public class Solution : IDay
{
    private const int DialSize = 100;
    private const int StartPosition = 50;

    /// <summary>
    /// Counts how often the dial points at 0 after a rotation.
    /// </summary>
    public Answer Part1(string input)
    {
        var position = StartPosition;
        var zeros = 0;
        foreach (var rotation in ParseRotations(input))
        {
            position = (position + rotation.Offset).Mod(DialSize);
            if (position == 0)
            {
                zeros++;
            }
        }

        return zeros;
    }

    /// <summary>
    /// Counts every click that makes the dial point at 0, during or at the end of a rotation.
    /// </summary>
    public Answer Part2(string input)
    {
        var position = StartPosition;
        var zeros = 0;
        foreach (var rotation in ParseRotations(input))
        {
            zeros += CountZeroClicks(position, rotation);
            position = (position + rotation.Offset).Mod(DialSize);
        }

        return zeros;
    }

    /// <summary>
    /// Turning right from <paramref name="position"/> hits 0 once per full hundred reached.
    /// Turning left is the same as turning right on a mirrored dial, where position p becomes (100 - p) mod 100.
    /// </summary>
    private static int CountZeroClicks(int position, Rotation rotation)
    {
        var distanceToZeroPosition = rotation.Direction == Direction.Right
            ? position
            : (DialSize - position).Mod(DialSize);
        return (distanceToZeroPosition + rotation.Distance) / DialSize;
    }

    private static IEnumerable<Rotation> ParseRotations(string input)
    {
        return input.Lines().Select(Rotation.Parse);
    }
}
