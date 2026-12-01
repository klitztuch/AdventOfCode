using AdventOfCode;

namespace Year2021.Day3;

[Day(2021, 3)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day3.Part1.Calculate(Helper.ParseBitArrays(input));

    public Answer Part2(string input) => throw new NotImplementedException();
}
