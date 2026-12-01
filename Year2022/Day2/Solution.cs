using AdventOfCode;

namespace Year2022.Day2;

[Day(2022, 2)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day2.Part1.Calculate(Helper.ParseMoves(input));

    public Answer Part2(string input) => Day2.Part2.Calculate(Helper.ParseMoves(input));
}
