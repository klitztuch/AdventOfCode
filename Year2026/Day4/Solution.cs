using AdventOfCode;

namespace Year2026.Day4;

[Day(2026, 4)]
public class Solution : IDay
{
    public Answer Part1(string input)
    {
        return input.Lines().Sum(ShortestInstructionCount);
    }

    public Answer Part2(string input)
    {
        return ShortestInstructionCount(string.Concat(input.Lines()));
    }

    /// <summary>
    ///     Finds the fewest instructions the printer needs to reproduce a barcode.
    /// </summary>
    /// <remarks>
    ///     The printer repeats its instructions, so a length of <c>n</c> works when all known colors at positions
    ///     with the same <c>index % n</c> are equal. Unknown colors (<c>?</c>) can be printed as anything.
    /// </remarks>
    private static int ShortestInstructionCount(string barcode)
    {
        for (var length = 1; length < barcode.Length; length++)
        {
            if (IsConsistent(barcode, length))
            {
                return length;
            }
        }

        return Math.Max(barcode.Length, 1);
    }

    private static bool IsConsistent(string barcode, int length)
    {
        var seen = new Dictionary<int, char>();
        for (var i = 0; i < barcode.Length; i++)
        {
            var color = barcode[i];
            if (color == '?')
            {
                continue;
            }

            if (seen.TryGetValue(i % length, out var existing) && existing != color)
            {
                return false;
            }

            seen[i % length] = color;
        }

        return true;
    }
}
