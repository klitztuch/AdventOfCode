namespace Year2025.Day3;

public record BatteryBank(int[] Batteries)
{
    public static BatteryBank Parse(string input)
    {
        return new BatteryBank([.. input.Select(o => int.Parse(o.ToString()))]);
    }

    /// <summary>
    /// Calculates the maximum joltage that can be formed by selecting the specified number of batteries in their original order.
    /// </summary>
    /// <param name="digits">The number of batteries to include in the resulting joltage.</param>
    /// <returns>The largest joltage value that can be produced.</returns>
    public long MaxJoltage(int digits)
    {
        var joltage = 0L;
        var start = 0;
        for (var remaining = digits; remaining > 0; remaining--)
        {
            var candidates = Batteries[start..^(remaining - 1)];
            var max = candidates.Max();
            start += Array.IndexOf(candidates, max) + 1;
            joltage = joltage * 10 + max;
        }
        return joltage;
    }
}
