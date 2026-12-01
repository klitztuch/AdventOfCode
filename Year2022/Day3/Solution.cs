using AdventOfCode;

namespace Year2022.Day3;

[Day(2022, 3)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day3.Part1.Calculate(Helper.ParseStringArray(input));

    public Answer Part2(string input) => Day3.Part2.Calculate(Helper.ParseStringArray(input));
}
