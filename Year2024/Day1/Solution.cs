using AdventOfCode;

namespace Year2024.Day1;

[Day(2024, 1)]
public class Solution : IDay
{
    /// <summary>
    ///     Pairs the smallest numbers of both lists, the second smallest, and so on,
    ///     and sums up the distances of all pairs.
    /// </summary>
    public Answer Part1(string input)
    {
        var (left, right) = ParseLists(input);
        return left.Order().Zip(right.Order(), (a, b) => Math.Abs(a - b)).Sum();
    }

    /// <summary>
    ///     Sums up every number of the left list multiplied by how often it appears in the right list.
    /// </summary>
    public Answer Part2(string input)
    {
        var (left, right) = ParseLists(input);
        var occurrences = right.CountBy(value => value).ToDictionary();
        return left.Sum(value => (long)value * occurrences.GetValueOrDefault(value));
    }

    private static (List<int> Left, List<int> Right) ParseLists(string input)
    {
        var left = new List<int>();
        var right = new List<int>();
        foreach (var line in input.Lines())
        {
            var values = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            left.Add(int.Parse(values[0]));
            right.Add(int.Parse(values[1]));
        }

        return (left, right);
    }
}
