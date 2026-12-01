using Year2022.Day3;

namespace AdventOfCode.Tests.Year2022;

public class Day3Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("157", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("70", CreateSolution().Part2(Example()).Value);
    }
}
