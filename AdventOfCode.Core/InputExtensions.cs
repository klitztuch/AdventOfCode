namespace AdventOfCode;

public static class InputExtensions
{
    /// <summary>
    /// Splits the input into lines. Behaves like <see cref="File.ReadAllLines(string)"/>,
    /// i.e. a trailing newline does not produce an empty last line.
    /// </summary>
    public static string[] Lines(this string input)
    {
        var lines = input.ReplaceLineEndings("\n").Split('\n');
        return lines.Length > 0 && lines[^1].Length == 0 ? lines[..^1] : lines;
    }
}
