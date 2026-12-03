using Xunit;

public class PositiveIntegerParserTests
{
    [Theory]
    [InlineData("25", 25)]
    [InlineData("  42  ", 42)]
    [InlineData("1", 1)]
    public void TryParsePositive_ValidInput_ReturnsTrue(
        string input,
        int expected)
    {
        var result = PositiveIntegerParser.TryParsePositive(
            input,
            out int value
        );

        Assert.True(result);
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-10")]
    [InlineData("hello")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("999999999999999999999")]
    public void TryParsePositive_InvalidInput_ReturnsFalse(
        string input)
    {
        var result = PositiveIntegerParser.TryParsePositive(
            input,
            out int value
        );

        Assert.False(result);
        Assert.Equal(0, value);
    }

    [Fact]
    public void TryParsePositive_NullInput_ReturnsFalse()
    {
        var result = PositiveIntegerParser.TryParsePositive(
            null!,
            out int value
        );

        Assert.False(result);
        Assert.Equal(0, value);
    }
}