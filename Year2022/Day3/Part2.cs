using System.Text;

namespace Year2022.Day3;

public static class Part2
{
    public static int Calculate(string[] rucksacks)
    {
        var index = 0;
        var groups = rucksacks.GroupBy(o => index++ / 3);
        var points = 0;
        var duplicates = new List<string>();
        foreach (var group in groups)
        {
            var members = group.ToArray();
            var firstBytes = Encoding.ASCII.GetBytes(members[0]);
            var secondBytes = Encoding.ASCII.GetBytes(members[1]);
            var thirdBytes = Encoding.ASCII.GetBytes(members[2]);

            duplicates.Add(Encoding.ASCII.GetString(firstBytes.Intersect(secondBytes).Intersect(thirdBytes).ToArray()));
        }
        points = duplicates.Select(Helper.Item2Points)
                    .Sum();
        return points;
    }
}
