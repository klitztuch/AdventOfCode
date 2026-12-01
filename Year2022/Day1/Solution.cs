using AdventOfCode;

namespace Year2022.Day1;

[Day(2022, 1)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day1.Part1.Calculate(Helper.ParseStringArray(input));

    public Answer Part2(string input) => Day1.Part2.Calculate(Helper.ParseStringArray(input));
}
