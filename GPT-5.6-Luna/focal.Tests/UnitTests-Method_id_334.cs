using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact]
void TestEmptyPointsReturnZero()
{
    var point1 = System.Array.Empty<double>();
    var point2 = System.Array.Empty<double>();

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.Equal(0d, result);
}
[Xunit.Fact]
void TestSingleDimensionReturnsAbsoluteDifference()
{
    var point1 = new[] { 5d };
    var point2 = new[] { 2d };

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.Equal(3d, result);
}
[Xunit.Fact]
void TestMultipleDimensionsSumsAbsoluteDifferences()
{
    var point1 = new[] { 1d, -2d, 5.5d, 0d };
    var point2 = new[] { -3d, 4d, 2.5d, -1d };

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.Equal(14d, result);
}
[Xunit.Fact]
void TestIdenticalPointsReturnZero()
{
    var point1 = new[] { -4.25d, 0d, 9d };
    var point2 = new[] { -4.25d, 0d, 9d };

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.Equal(0d, result);
}
[Xunit.Fact]
void TestDifferentDimensionalityThrowsArgumentException()
{
    var point1 = new[] { 1d, 2d };
    var point2 = new[] { 1d };

    var exception = Xunit.Assert.Throws<System.ArgumentException>(() => Method_id_334.Distance(point1, point2));

    Xunit.Assert.Equal("Both points should have the same dimensionality", exception.Message);
}
[Xunit.Fact]
void TestNullFirstPointThrowsNullReferenceException()
{
    var point2 = new[] { 1d };

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_334.Distance(null, point2));
}
[Xunit.Fact]
void TestNullSecondPointThrowsNullReferenceException()
{
    var point1 = new[] { 1d };

    Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_334.Distance(point1, null));
}
[Xunit.Fact]
void TestPositiveAndNegativeInfinityProduceExpectedInfinity()
{
    var point1 = new[] { double.PositiveInfinity, 3d };
    var point2 = new[] { 1d, double.NegativeInfinity };

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.True(double.IsPositiveInfinity(result));
}
[Xunit.Fact]
void TestNaNCoordinateProducesNaNDistance()
{
    var point1 = new[] { double.NaN };
    var point2 = new[] { 1d };

    var result = Method_id_334.Distance(point1, point2);

    Xunit.Assert.True(double.IsNaN(result));
}
[Xunit.Fact]
void TestMinimumDoubleCoordinateThrowsOverflowException()
{
    var point1 = new[] { double.MinValue };
    var point2 = new[] { 0d };

    Xunit.Assert.Throws<System.OverflowException>(() => Method_id_334.Distance(point1, point2));
}

    }
}
