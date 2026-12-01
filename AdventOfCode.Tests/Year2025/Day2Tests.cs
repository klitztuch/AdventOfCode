using Year2025.Day2;

namespace AdventOfCode.Tests.Year2025;

public class Day2Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example()
    {
        Assert.Equal("1227775554", CreateSolution().Part1(Example()).Value);
    }

    [Fact]
    public void Part1_Input()
    {
        Assert.Equal(ExpectedAnswer(1), CreateSolution().Part1(Input()).Value);
    }
    
    [Fact]
    public void Part2_Example()
    {
        Assert.Equal("4174379265", CreateSolution().Part2(Example()).Value);
    }

    [Fact]
    public void Part2_Input()
    {
        Assert.Equal(ExpectedAnswer(2), CreateSolution().Part2(Input()).Value);
    }
}
