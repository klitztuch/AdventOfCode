using AdventOfCode;
namespace Year2022.Day4;

public static class Helper
{
    public static Tuple<IEnumerable<int>, IEnumerable<int>>[] ParseEnumerableTuples(string input)
    {
        var file = input.Lines().Select(o =>
        {
            var pair = o.Split(',');
            var first = pair[0].Split('-');
            var second = pair[1].Split('-');
            int.TryParse(first[0], out int firstStart);
            int.TryParse(first[1], out int firstEnd);
            int.TryParse(second[0], out int secondStart);
            int.TryParse(second[1], out int secondEnd);
            return new Tuple<IEnumerable<int>, IEnumerable<int>>(
            Enumerable.Range(firstStart, firstEnd - firstStart + 1),
            Enumerable.Range(secondStart, secondEnd - secondStart + 1)
            );
        });
        return file.ToArray();
    }
}
