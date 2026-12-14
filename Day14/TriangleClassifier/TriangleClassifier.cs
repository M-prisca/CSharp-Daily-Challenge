
public enum TriangleType
{
    Invalid,
    Equilateral,
    Isosceles,
    Scalene
}

public static class TriangleClassifier
{
    public static TriangleType Classify(int a, int b, int c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
        {
            return TriangleType.Invalid;
        }

        if ((long)a + b <= c ||
            (long)a + c <= b ||
            (long)b + c <= a)
        {
            return TriangleType.Invalid;
        }

        if (a == b && b == c)
        {
            return TriangleType.Equilateral;
        }

        if (a == b || a == c || b == c)
        {
            return TriangleType.Isosceles;
        }

        return TriangleType.Scalene;
    }
}
