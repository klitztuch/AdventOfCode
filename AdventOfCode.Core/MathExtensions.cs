namespace AdventOfCode;

public static class MathExtensions
{
    /// <summary>
    /// Mathematical modulo: unlike the C# remainder operator <c>%</c>, the result always lies in
    /// <c>[0, modulus)</c>, also for negative values (<c>-18.Mod(100) == 82</c>, while <c>-18 % 100 == -18</c>).
    /// </summary>
    public static int Mod(this int value, int modulus)
    {
        return (value % modulus + modulus) % modulus;
    }
}
