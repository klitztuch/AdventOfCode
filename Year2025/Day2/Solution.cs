using AdventOfCode;

namespace Year2025.Day2;

[Day(2025, 2)]
public class Solution : IDay
{
    /// <summary>
    ///     Sums all IDs that consist of a digit sequence repeated twice.
    /// </summary>
    public Answer Part1(string input)
    {
        return ParseRanges(input)
            .SelectMany(range => range.Ids)
            .Where(IsSequenceRepeatedTwice)
            .Sum();
    }

    public Answer Part2(string input)
    {
        return ParseRanges(input)
            .SelectMany(range => range.Ids)
            .Where(IsSequenceRepeatedAtLeastTwice)
            .Sum();
    }

    private static bool IsSequenceRepeatedAtLeastTwice(long id)
    {
        var digits = CountDigits(id);
        return (from k in Enumerable.Range(1, digits / 2) where digits % k == 0 select (PowerOfTen(digits) - 1) / (PowerOfTen(k) - 1)).Any(value => id % value == 0);
    }

    /// <summary>
    ///     An ID with 2k digits made of a k-digit sequence s repeated twice equals s * (10^k + 1),
    ///     e.g. 123123 = 123 * 1001.
    /// </summary>
    private static bool IsSequenceRepeatedTwice(long id)
    {
        var digits = CountDigits(id);
        if (digits % 2 != 0) return false;

        return id % (PowerOfTen(digits / 2) + 1) == 0;
    }

    private static int CountDigits(long value)
    {
        var digits = 1;
        while (value >= 10)
        {
            value /= 10;
            digits++;
        }

        return digits;
    }

    private static long PowerOfTen(int exponent)
    {
        var result = 1L;
        for (var i = 0; i < exponent; i++) result *= 10;

        return result;
    }

    private static IEnumerable<IdRange> ParseRanges(string input)
    {
        return input.Trim().Split(',').Select(IdRange.Parse);
    }
}