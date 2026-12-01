using AdventOfCode;

namespace Year2022.Day4;

[Day(2022, 4)]
public class Solution : IDay
{
    public Answer Part1(string input) => Day4.Part1.Calculate(Helper.ParseEnumerableTuples(input));

    public Answer Part2(string input) => Day4.Part2.Calculate(Helper.ParseEnumerableTuples(input));
}
