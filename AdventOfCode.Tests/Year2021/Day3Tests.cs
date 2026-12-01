using Year2021.Day3;

namespace AdventOfCode.Tests.Year2021;

public class Day3Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("198", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("230", CreateSolution().Part2(Example()).Value);
    }
}
