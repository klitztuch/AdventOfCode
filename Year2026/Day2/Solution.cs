using AdventOfCode;

namespace Year2026.Day2;

[Day(2026, 2)]
public class Solution : IDay
{
    /// <summary>
    ///     The total number of positions in the circular waypoint route.
    /// </summary>
    /// <remarks>
    ///     Used as the modulus for waypoint ordering and distance calculations, where a full loop has this distance.
    /// </remarks>
    private const int WaypointCount = 6;

    public Answer Part1(string input)
    {
        return TravelDistance(ParseWaypoints(input));
    }

    public Answer Part2(string input)
    {
        return TravelDistance(RearrangeProgram(ParseWaypoints(input)));
    }

    private static int TravelDistance(IEnumerable<Waypoint> program)
    {
        var position = new Waypoint(0);
        var distance = 0;
        foreach (var nextWaypoint in program)
        {
            distance += CalculateDistance(position, nextWaypoint);
            position = nextWaypoint;
        }

        return distance;
    }

    /// <summary>
    ///     Reorders the waypoint program to maximize travel distance from the red starting position.
    /// </summary>
    /// <param name="program">The waypoint sequence to reorder.</param>
    /// <returns>The waypoints ordered by descending adjusted position, with red first.</returns>
    private static IEnumerable<Waypoint> RearrangeProgram(IEnumerable<Waypoint> program)
    {
        return program.OrderByDescending(waypoint => (waypoint.Position - 1).Mod(WaypointCount));
    }

    /// <summary>
    ///     Converts each color character in the input into its corresponding waypoint.
    /// </summary>
    /// <param name="input">The sequence of color characters to parse.</param>
    /// <return>The parsed waypoints in the same order as the input.</return>
    private static IEnumerable<Waypoint> ParseWaypoints(string input)
    {
        return input.Select(Waypoint.Parse);
    }

    /// <summary>
    ///     Calculates the forward travel distance from the current waypoint to the next waypoint on the
    ///     six-position route, counting a return to the same position as one full circuit.
    /// </summary>
    /// <param name="currentWaypoint">The waypoint where travel starts.</param>
    /// <param name="nextWaypoint">The waypoint where travel ends.</param>
    /// <returns>The number of positions traveled to reach the next waypoint.</returns>
    private static int CalculateDistance(Waypoint currentWaypoint, Waypoint nextWaypoint)
    {
        var currentPosition = currentWaypoint.Position;
        var nextPosition = nextWaypoint.Position;

        return currentPosition == nextPosition
            ? WaypointCount
            : (nextPosition - currentPosition).Mod(WaypointCount);
    }
}