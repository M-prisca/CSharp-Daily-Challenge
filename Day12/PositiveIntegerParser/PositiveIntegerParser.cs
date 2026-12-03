public static class PositiveIntegerParser
{
    public static bool TryParsePositive(
        string input, out int value
    )
    {
        value = 0;
        if (int.TryParse(input, out int parsedValue) && parsedValue > 0)
        {
            value = parsedValue;
            return true;
        }
        return false;
    }
}