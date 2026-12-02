using AdventOfCode;

namespace Year2025.Day3;

[Day(2025, 3)]
public class Solution : IDay
{
    public Answer Part1(string input)
    {
        return ParseBatteryBanks(input).Sum(batteryBank => batteryBank.MaxJoltage(2));
    }

    public Answer Part2(string input)
    {
        return ParseBatteryBanks(input).Sum(batteryBank => batteryBank.MaxJoltage(12));
    }

    private static IEnumerable<BatteryBank> ParseBatteryBanks(string input)
    {
        return input.Lines().Select(BatteryBank.Parse);
    }
}
