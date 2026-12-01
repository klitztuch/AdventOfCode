using Year2022.Day5;

namespace AdventOfCode.Tests.Year2022;

public class Day5Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("CMZ", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("MCD", CreateSolution().Part2(Example()).Value);
    }
}
