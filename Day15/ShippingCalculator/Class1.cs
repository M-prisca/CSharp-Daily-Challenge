
public static class ShippingCalculator
{
    public static decimal CalculateShipping(
        decimal orderSubtotal,
        bool expressDelivery)
    {
        if (orderSubtotal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(orderSubtotal));
        }

        decimal shippingFee = orderSubtotal < 50.00m ? 5.00m : 0.00m;

        if (expressDelivery)
        {
            shippingFee += 8.00m;
        }

        return shippingFee;
    }
}
