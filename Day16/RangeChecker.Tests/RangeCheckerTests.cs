
using System;
using Xunit;

public class RangeCheckerTests
{
    [Fact]
    public void IsWithinRange_ValueInsideRange_ReturnsTrue()
    {
        var result = RangeChecker.IsWithinRange(5, 1, 10);

        Assert.True(result);
    }

    [Theory]
    [InlineData(1, 1, 10)]
    [InlineData(10, 1, 10)]
    public void IsWithinRange_ValueAtBoundary_ReturnsTrue(
        int value,
        int minimum,
        int maximum)
    {
        var result = RangeChecker.IsWithinRange(
            value,
            minimum,
            maximum
        );

        Assert.True(result);
    }

    [Theory]
    [InlineData(0, 1, 10)]
    [InlineData(11, 1, 10)]
    public void IsWithinRange_ValueOutsideRange_ReturnsFalse(
        int value,
        int minimum,
        int maximum)
    {
        var result = RangeChecker.IsWithinRange(
            value,
            minimum,
            maximum
        );

        Assert.False(result);
    }

    [Fact]
    public void IsWithinRange_MinimumGreaterThanMaximum_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => RangeChecker.IsWithinRange(5, 10, 1)
        );
    }

    [Fact]
    public void IsWithinRange_WithStrings_UsesComparableImplementation()
    {
        var result = RangeChecker.IsWithinRange(
            "mango",
            "apple",
            "orange"
        );

        Assert.True(result);
    }
}
