using Year2022.Day2;

namespace AdventOfCode.Tests.Year2022;

public class Day2Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("15", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part1_Input()
    {
        Assert.Equal(ExpectedAnswer(1), CreateSolution().Part1(Input()).Value);
    }

    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("12", CreateSolution().Part2(Example()).Value);
    }

    [Fact]
    public void Part2_Input()
    {
        Assert.Equal(ExpectedAnswer(2), CreateSolution().Part2(Input()).Value);
    }
}
