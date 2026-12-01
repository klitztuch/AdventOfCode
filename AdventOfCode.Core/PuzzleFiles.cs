using System.Reflection;

namespace AdventOfCode;

/// <summary>
/// Locates the local (git-ignored) puzzle files of a day:
/// <list type="bullet">
/// <item><c>Input/{year}/day{day}.txt</c> - personal puzzle input</item>
/// <item><c>Input/{year}/day{day}.{name}.txt</c> - example input from the puzzle text (default name: <c>example</c>)</item>
/// <item><c>Input/{year}/day{day}.answers</c> - confirmed answers, one line per part</item>
/// </list>
/// </summary>
public sealed class PuzzleFiles(int year, int day, string? root = null)
{
    public int Year { get; } = year;
    public int Day { get; } = day;
    public string Root { get; } = root ?? Path.Combine(AppContext.BaseDirectory, "Input");

    private string Directory => Path.Combine(Root, Year.ToString());

    public string InputPath => Path.Combine(Directory, $"day{Day}.txt");
    public string AnswersPath => Path.Combine(Directory, $"day{Day}.answers");
    public string ExamplePath(string name = "example") => Path.Combine(Directory, $"day{Day}.{name}.txt");

    public string? ReadInput() => ReadIfExists(InputPath);
    public string? ReadExample(string name = "example") => ReadIfExists(ExamplePath(name));

    /// <summary>Returns the confirmed answer for a part (1 or 2), or <c>null</c> if none is recorded.</summary>
    public string? ReadAnswer(int part)
    {
        if (!File.Exists(AnswersPath))
        {
            return null;
        }

        var answer = File.ReadAllLines(AnswersPath).ElementAtOrDefault(part - 1)?.Trim();
        return string.IsNullOrEmpty(answer) ? null : answer;
    }

    /// <summary>Creates the files accessor for a solution type based on its <see cref="DayAttribute"/>.</summary>
    public static PuzzleFiles For(Type solutionType, string? root = null)
    {
        var attribute = solutionType.GetCustomAttribute<DayAttribute>()
                        ?? throw new ArgumentException($"{solutionType.FullName} has no [Day] attribute.", nameof(solutionType));
        return new PuzzleFiles(attribute.Year, attribute.Day, root);
    }

    private static string? ReadIfExists(string path) => File.Exists(path) ? File.ReadAllText(path) : null;
}
