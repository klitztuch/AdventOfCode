namespace Year2026.Day2;

public record Waypoint(int Position)
{
    public static Waypoint Parse(char input)
    {
        var color = input switch
        {
            'r' => Color.Red,
            'o' => Color.Orange,
            'y' => Color.Yellow,
            'g' => Color.Green,
            'b' => Color.Blue,
            'v' => Color.Violet,
            _ => throw new ArgumentException("Invalid color", nameof(input))
        };
        return new Waypoint((int)color);
    }
}