using Year2022.Day5.Model;

namespace Year2022.Day5;

public static class Part1
{
    public static string Calculate(List<Stack<char>> crates, List<Move> moves)
    {
        foreach (var move in moves)
        {
            for (int i = 0; i < move.Count; i++)
            {
                var crate = crates[move.From].Pop();
                crates[move.To].Push(crate);
            }
        }

        return new string(crates.Select(o => o.Pop()).ToArray());
    }
}
