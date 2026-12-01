namespace AdventOfCode.Tests.Core;

public class MathExtensionsTests
{
    [Theory]
    [InlineData(18, 100, 18)]
    [InlineData(100, 100, 0)]
    [InlineData(250, 100, 50)]
    [InlineData(-18, 100, 82)]
    [InlineData(-100, 100, 0)]
    [InlineData(-250, 100, 50)]
    public void Mod_ReturnsValueInRange(int value, int modulus, int expected)
    {
        Assert.Equal(expected, value.Mod(modulus));
    }
}
