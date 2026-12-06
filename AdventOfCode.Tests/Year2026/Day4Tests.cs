using Year2026.Day4;

namespace AdventOfCode.Tests.Year2026;

public class Day4Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("16", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part1_Input()
    {
        Assert.Equal(ExpectedAnswer(1), CreateSolution().Part1(Input()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("16", CreateSolution().Part2(Example("example2")).Value);
    }

    [Fact]
    public void Part2_Input()
    {
        Assert.Equal(ExpectedAnswer(2), CreateSolution().Part2(Input()).Value);
    }
}
