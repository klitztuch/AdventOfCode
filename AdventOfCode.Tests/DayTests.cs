namespace AdventOfCode.Tests;

/// <summary>
///     Base class for the tests of one day. Derive from it to get the input tests for free:
///     they compare the solution against the confirmed answers in <c>Input/{year}/day{day}.answers</c>
///     and are skipped when the input or the answer is missing.
///     Add example tests in the derived class using <see cref="Example" />.
/// </summary>
public abstract class DayTests<TDay> where TDay : IDay, new()
{
    protected PuzzleFiles Files { get; } = PuzzleFiles.For(typeof(TDay));

    /// <summary>Creates the solution under test. Override to set example-specific parameters.</summary>
    protected virtual TDay CreateSolution()
    {
        return new TDay();
    }

    [Fact]
    public void Part1_Input()
    {
        AssertInput(1, (solution, input) => solution.Part1(input));
    }

    [Fact]
    public void Part2_Input()
    {
        AssertInput(2, (solution, input) => solution.Part2(input));
    }

    /// <summary>Reads an example file (<c>day{day}.{name}.txt</c>), skipping the test if it does not exist.</summary>
    protected string Example(string name = "example")
    {
        var example = Files.ReadExample(name);
        Assert.SkipWhen(string.IsNullOrWhiteSpace(example), $"Example file missing or empty: {Files.ExamplePath(name)}");
        return example;
    }

    private void AssertInput(int part, Func<TDay, string, Answer> run)
    {
        var input = Files.ReadInput();
        Assert.SkipWhen(input is null, $"Input missing: {Files.InputPath}");

        var expected = Files.ReadAnswer(part);
        Assert.SkipWhen(expected is null, $"No confirmed answer for part {part} in {Files.AnswersPath}");

        Assert.Equal(expected, run(CreateSolution(), input).Value);
    }
}