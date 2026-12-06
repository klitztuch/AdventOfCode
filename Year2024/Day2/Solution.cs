using AdventOfCode;

namespace Year2024.Day2;

[Day(2024, 2)]
public class Solution : IDay
{
    public Answer Part1(string input)
    {
        return ParseReports(input).Count(IsSafe);
    }

    /// <summary>
    ///     Like part 1, but a report is also safe if removing a single level makes it safe.
    /// </summary>
    public Answer Part2(string input)
    {
        return ParseReports(input).Count(IsSafeWithDampener);
    }

    /// <summary>
    ///     Safe means strictly increasing or strictly decreasing, with every step between 1 and 3.
    /// </summary>
    private static bool IsSafe(int[] levels)
    {
        var steps = levels.Zip(levels.Skip(1), (current, next) => next - current).ToArray();
        return steps.All(step => step is >= 1 and <= 3) || steps.All(step => step is <= -1 and >= -3);
    }

    private static bool IsSafeWithDampener(int[] levels)
    {
        return IsSafe(levels) || Enumerable.Range(0, levels.Length).Any(i => IsSafe(levels.Where((_, index) => index != i).ToArray()));
    }

    private static IEnumerable<int[]> ParseReports(string input)
    {
        return input.Lines().Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray());
    }
}
