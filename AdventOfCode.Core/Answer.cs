using System.Globalization;

namespace AdventOfCode;

/// <summary>
/// The answer to a puzzle part. Thanks to the implicit conversions a solution can
/// simply return a <c>string</c>, <c>int</c> or <c>long</c>.
/// </summary>
public readonly record struct Answer(string Value)
{
    public static implicit operator Answer(string value) => new(value);
    public static implicit operator Answer(int value) => new(value.ToString(CultureInfo.InvariantCulture));
    public static implicit operator Answer(long value) => new(value.ToString(CultureInfo.InvariantCulture));

    public override string ToString() => Value;
}
