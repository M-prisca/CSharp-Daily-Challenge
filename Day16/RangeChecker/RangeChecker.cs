using System;

public static class RangeChecker
{
    public static bool IsWithinRange<T>(
        T value,
        T minimum,
        T maximum)
        where T : IComparable<T>
    {
        if (minimum.CompareTo(maximum) > 0)
        {
            throw new ArgumentException(
                "Minimum cannot be greater than maximum.");
        }

        return value.CompareTo(minimum) >= 0 &&
               value.CompareTo(maximum) <= 0;
    }
}