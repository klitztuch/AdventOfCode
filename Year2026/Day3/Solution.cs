using AdventOfCode;

namespace Year2026.Day3;

[Day(2026, 3)]
public class Solution : IDay
{
    public Answer Part1(string input)
    {
        return CountSquares(ParseInput(input), false);
    }

    public Answer Part2(string input)
    {
        return CountSquares(ParseInput(input), true);
    }

    private static ForestSlot[][] ParseInput(string input)
    {
        return
        [
            .. input.Lines()
                .Select((line, y) => line.Select((c, x) => ForestSlot.Parse(c, x, y)).ToArray())
        ];
    }

    /// <summary>
    ///     Counts the squares whose four corners are all trees.
    /// </summary>
    /// <param name="forest">The forest grid, indexed as <c>forest[y][x]</c>.</param>
    /// <param name="includeRotated">Whether squares at any rotation count, or only axis-aligned ones.</param>
    /// <remarks>
    ///     Every square is counted once, from the one corner whose edge vector has
    ///     <c>stepRight &gt;= 1</c> and <c>stepDown &gt;= 0</c>.
    /// </remarks>
    private static int CountSquares(ForestSlot[][] forest, bool includeRotated)
    {
        // No step can be larger than the longer side of the grid; IsTree rejects everything outside of it.
        var limit = Math.Max(forest.Length, forest.Max(row => row.Length));
        var maxStepDown = includeRotated ? limit : 0;

        var count = 0;
        foreach (var slot in forest.SelectMany(row => row).Where(slot => slot.Type == ForestType.Tree))
        {
            for (var stepRight = 1; stepRight <= limit; stepRight++)
            {
                for (var stepDown = 0; stepDown <= maxStepDown; stepDown++)
                {
                    if (IsSquare(forest, slot.Coordinate, stepRight, stepDown))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    /// <summary>
    ///     Checks whether the square starting at <paramref name="origin" /> is made of trees on all four corners.
    /// </summary>
    /// <param name="forest">The forest grid, indexed as <c>forest[y][x]</c>.</param>
    /// <param name="origin">The first corner of the square.</param>
    /// <param name="stepRight">Steps to the right from the origin to the second corner.</param>
    /// <param name="stepDown">Steps down from the origin to the second corner (0 for axis-aligned squares).</param>
    private static bool IsSquare(ForestSlot[][] forest, Coordinate origin, int stepRight, int stepDown)
    {
        var x = origin.X;
        var y = origin.Y;
        return IsTree(forest, x, y)
               && IsTree(forest, x + stepRight, y + stepDown)
               && IsTree(forest, x - stepDown, y + stepRight)
               && IsTree(forest, x + stepRight - stepDown, y + stepRight + stepDown);
    }

    /// <summary>
    ///     Checks whether the position lies inside the forest and holds a tree.
    /// </summary>
    private static bool IsTree(ForestSlot[][] forest, int x, int y)
    {
        return y >= 0
               && y < forest.Length
               && x >= 0
               && x < forest[y].Length
               && forest[y][x].Type == ForestType.Tree;
    }
}
