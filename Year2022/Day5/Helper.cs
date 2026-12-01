using AdventOfCode;
using System.Text.RegularExpressions;
using Year2022.Day5.Model;

namespace Year2022.Day5;

public static class Helper
{
    public static List<Stack<char>> ParseInput(string input)
    {
        var file = input.Lines();

        int lineBreakNumber = 0;
        for (int i = 0; i < file.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(file[i]))
            {
                lineBreakNumber = i;
                break;
            }
        }

        // create moves
        var moves = CreateMoves(file.Skip(lineBreakNumber).ToArray());
        return new List<Stack<char>>();
    }

    private static List<Move> CreateMoves(string[] lines)
    {
        var moves = new List<Move>();
        var regex = new Regex(@".*(\d).*(\d).*(\d)");
        foreach (var move in lines)
        {
            var match = regex.Match(move);
            int.TryParse(match.Groups[0].Value, out int count);
            int.TryParse(match.Groups[1].Value, out int from);
            int.TryParse(match.Groups[2].Value, out int to);
            moves.Add(new Move()
            {
                Count = count,
                From = from,
                To = to
            });
        }
        return moves;
    }
}
