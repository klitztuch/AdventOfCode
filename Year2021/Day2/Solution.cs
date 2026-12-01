using AdventOfCode;

namespace Year2021.Day2;

[Day(2021, 2)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day2.Part1.Calculate(Helper.ParseCommandArray(input));

    public Answer Part2(string input) => Day2.Part2.Calculate(Helper.ParseCommandArray(input));
}
