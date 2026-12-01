namespace Year2025.Day2;

/// <summary>
/// An inclusive range of product IDs, e.g. <c>11-22</c>.
/// </summary>
public record IdRange(long Start, long End)
{
    /// <summary>
    /// All IDs from <see cref="Start"/> to <see cref="End"/>, both inclusive.
    /// </summary>
    public IEnumerable<long> Ids => Enumerable.Sequence(Start, End, 1L);

    public static IdRange Parse(string range)
    {
        var parts = range.Split('-');
        return new IdRange(long.Parse(parts[0]), long.Parse(parts[1]));
    }
}
