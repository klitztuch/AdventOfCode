using Year2026.Day1;

namespace AdventOfCode.Tests.Year2026;

public class Day1Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("186276", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part1_Input()
    {
        Assert.Equal(ExpectedAnswer(1), CreateSolution().Part1(Input()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("193050", CreateSolution().Part2(Example()).Value);
    }

    [Fact]
    public void Part2_Input()
    {
        Assert.Equal(ExpectedAnswer(2), CreateSolution().Part2(Input()).Value);
    }
}
