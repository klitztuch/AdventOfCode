using AdventOfCode;

namespace Year2025.Day1;

[Day(2025, 1)]
public class Solution : IDay
{
    public Answer Part1(string input)
    {
        // TODO: carried over from the old stub - currently only counts the rotations
        var rotations = input.Lines()
            .Select(o => new { Rotation = o[0], Count = int.Parse(o[1..]) });
        return rotations.Count();
    }

    public Answer Part2(string input) => throw new NotImplementedException();
}
