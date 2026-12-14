
using Xunit;

public class TriangleClassifierTests
{
    [Fact]
    public void Classify_AllSidesEqual_ReturnsEquilateral()
    {
        var result = TriangleClassifier.Classify(4, 4, 4);

        Assert.Equal(TriangleType.Equilateral, result);
    }

    [Fact]
    public void Classify_AllSidesDifferent_ReturnsScalene()
    {
        var result = TriangleClassifier.Classify(3, 4, 5);

        Assert.Equal(TriangleType.Scalene, result);
    }

    [Fact]
    public void Classify_FirstAndThirdSidesEqual_ReturnsIsosceles()
    {
        var result = TriangleClassifier.Classify(5, 3, 5);

        Assert.Equal(TriangleType.Isosceles, result);
    }

    [Fact]
    public void Classify_DegenerateTriangle_ReturnsInvalid()
    {
        var result = TriangleClassifier.Classify(1, 2, 3);

        Assert.Equal(TriangleType.Invalid, result);
    }

    [Fact]
    public void Classify_ZeroSide_ReturnsInvalid()
    {
        var result = TriangleClassifier.Classify(0, 2, 2);

        Assert.Equal(TriangleType.Invalid, result);
    }
}
