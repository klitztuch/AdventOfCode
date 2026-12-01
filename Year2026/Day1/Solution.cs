using AdventOfCode;

namespace Year2026.Day1;

[Day(2026, 1)]
public class Solution : IDay
{
    /// <summary>
    /// Multiplies the three IDs that appear most often in the list.
    /// </summary>
    public Answer Part1(string input)
    {
        return MultiplyIds(CountIds(input).OrderByDescending(entry => entry.Value));
    }

    /// <summary>
    /// Multiplies the three IDs that appear least often in the list.
    /// </summary>
    public Answer Part2(string input)
    {
        return MultiplyIds(CountIds(input).OrderBy(entry => entry.Value));
    }

    private static IEnumerable<KeyValuePair<long, int>> CountIds(string input)
    {
        return input.Lines()
            .Select(long.Parse)
            .CountBy(id => id);
    }

    private static long MultiplyIds(IEnumerable<KeyValuePair<long, int>> rankedIds)
    {
        return rankedIds
            .Take(3)
            .Aggregate(1L, (product, entry) => product * entry.Key);
    }
}
