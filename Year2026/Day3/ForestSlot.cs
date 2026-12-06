namespace Year2026.Day3;

public record ForestSlot(Coordinate Coordinate, ForestType Type)
{
    public static ForestSlot Parse(char input, int x, int y)
    {
        var type = input switch
        {
            '.' => ForestType.Ground,
            '#' => ForestType.Tree,
            _ => throw new ArgumentException($"Unexpected forest character '{input}' at x:{x}, y:{y}.", nameof(input))
        };

        return new ForestSlot(new Coordinate(x, y), type);
    }
}

public readonly record struct Coordinate(int X, int Y);
