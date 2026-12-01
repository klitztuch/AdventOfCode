using AdventOfCode;

namespace Year2021.Day1;

[Day(2021, 1)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day1.Part1.Calculate(Helper.ParseIntArray(input));

    public Answer Part2(string input) => Day1.Part2.Calculate(Helper.ParseIntArray(input));
}
