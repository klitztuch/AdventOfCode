using Year2022.Day4;

namespace AdventOfCode.Tests.Year2022;

public class Day4Tests : DayTests<Solution>
{
    [Fact]
    public void Part1_Example() => Assert.Equal("2", CreateSolution().Part1(Example()).Value);

    [Fact]
    public void Part2_Example() => Assert.Equal("4", CreateSolution().Part2(Example()).Value);
}
