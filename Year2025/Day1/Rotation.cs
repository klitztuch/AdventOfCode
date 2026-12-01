namespace Year2025.Day1;

/// <summary>
/// A single rotation of the safe dial, e.g. <c>L68</c> or <c>R48</c>.
/// </summary>
public record Rotation(Direction Direction, int Distance)
{
    /// <summary>
    /// The distance as signed offset: negative to the left, positive to the right.
    /// </summary>
    public int Offset => Direction == Direction.Left ? -Distance : Distance;

    public static Rotation Parse(string line)
    {
        var direction = line[0] switch
        {
            'L' => Direction.Left,
            'R' => Direction.Right,
            _ => throw new FormatException($"Unknown direction in rotation '{line}'.")
        };
        return new Rotation(direction, int.Parse(line[1..]));
    }
}
