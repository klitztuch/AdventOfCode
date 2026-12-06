using Year2026.Day3;

namespace AdventOfCode.Tests.Year2026;

public class Day3Tests : DayTests<Solution>
{
    [Theory]
    [InlineData("example", 1)]
    [InlineData("example2", 1)]
    [InlineData("example3", 1)]
    [InlineData("example4", 1)]
    [InlineData("example5", 2)]
    [InlineData("example6", 2)]
    [InlineData("example7", 2)]
    [InlineData("example8", 2)]
    [InlineData("example9", 5)]
    [InlineData("example10", 30)]
    public void Part1_Example(string example, int expected)
    {
        Assert.Equal(expected.ToString(), CreateSolution().Part1(Example(example)).Value);
    }

    [Fact]
    public void Part1_Input()
    {
        Assert.Equal(ExpectedAnswer(1), CreateSolution().Part1(Input()).Value);
    }

    [Theory]
    [InlineData("p2example", 1)]
    [InlineData("p2example2", 1)]
    [InlineData("p2example3", 1)]
    [InlineData("p2example4", 1)]
    [InlineData("p2example5", 6)]
    [InlineData("p2example6", 6)]
    [InlineData("p2example7", 5)]
    [InlineData("p2example8", 196)]
    public void Part2_Example(string example, int expected)
    {
        Assert.Equal(expected.ToString(), CreateSolution().Part2(Example(example)).Value);
    }

    [Fact]
    public void Part2_Input()
    {
        Assert.Equal(ExpectedAnswer(2), CreateSolution().Part2(Input()).Value);
    }
}
