namespace AdventOfCode.Tests;

/// <summary>
///     Base class for the tests of one day. Provides access to the local puzzle files of the day
///     under test. Missing or empty files skip the test instead of failing it.
///     The facts themselves live in the derived class and call the solution directly, so that
///     "Find Usages" on a solution only lists the tests of that day.
/// </summary>
public abstract class DayTests<TDay> where TDay : IDay, new()
{
    protected PuzzleFiles Files { get; } = PuzzleFiles.For(typeof(TDay));

    /// <summary>Creates the solution under test. Override to set example-specific parameters.</summary>
    protected virtual TDay CreateSolution()
    {
        return new TDay();
    }

    /// <summary>Reads an example file (<c>day{day}.{name}.txt</c>), skipping the test if it is missing or empty.</summary>
    protected string Example(string name = "example")
    {
        var example = Files.ReadExample(name);
        Assert.SkipWhen(string.IsNullOrWhiteSpace(example), $"Example file missing or empty: {Files.ExamplePath(name)}");
        return example;
    }

    /// <summary>Reads the personal puzzle input (<c>day{day}.txt</c>), skipping the test if it is missing.</summary>
    protected string Input()
    {
        var input = Files.ReadInput();
        Assert.SkipWhen(input is null, $"Input missing: {Files.InputPath}");
        return input;
    }

    /// <summary>Reads the confirmed answer of a part from <c>day{day}.answers</c>, skipping the test if there is none.</summary>
    protected string ExpectedAnswer(int part)
    {
        var expected = Files.ReadAnswer(part);
        Assert.SkipWhen(expected is null, $"No confirmed answer for part {part} in {Files.AnswersPath}");
        return expected;
    }
}
