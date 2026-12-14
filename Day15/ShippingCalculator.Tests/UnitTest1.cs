
using System;
using Xunit;

public class ShippingCalculatorTests
{
    [Theory]
    [InlineData(30.00, false, 5.00)]
    [InlineData(50.00, false, 0.00)]
    [InlineData(80.00, false, 0.00)]
    [InlineData(30.00, true, 13.00)]
    [InlineData(50.00, true, 8.00)]
    [InlineData(80.00, true, 8.00)]
    [InlineData(0.00, false, 5.00)]
    public void CalculateShipping_ShouldReturnExpectedFee(
        decimal orderSubtotal,
        bool expressDelivery,
        decimal expectedFee)
    {
        var result = ShippingCalculator.CalculateShipping(
            orderSubtotal,
            expressDelivery);

        Assert.Equal(expectedFee, result);
    }

    [Fact]
    public void CalculateShipping_NegativeSubtotal_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ShippingCalculator.CalculateShipping(-1.00m, false));
    }
}
