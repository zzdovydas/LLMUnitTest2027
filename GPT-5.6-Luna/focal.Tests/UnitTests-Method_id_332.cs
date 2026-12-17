using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestDistanceReturnsMaximumAbsoluteDifference()
{
    var point1 = new[] { 1.0, -10.0, 3.0 };
    var point2 = new[] { 4.0, -2.0, -8.0 };

    var result = Method_id_332.Distance(point1, point2);

    Assert.Equal(11.0, result);
}
[Fact]
void TestDistanceReturnsZeroForIdenticalPoints()
{
    var point1 = new[] { -4.5, 0.0, 12.25 };
    var point2 = new[] { -4.5, 0.0, 12.25 };

    var result = Method_id_332.Distance(point1, point2);

    Assert.Equal(0.0, result);
}
[Fact]
void TestDistanceHandlesSingleDimension()
{
    var point1 = new[] { 3.5 };
    var point2 = new[] { -2.5 };

    var result = Method_id_332.Distance(point1, point2);

    Assert.Equal(6.0, result);
}
[Fact]
void TestDistanceThrowsForFirstPointWithFewerDimensions()
{
    var point1 = new[] { 1.0 };
    var point2 = new[] { 1.0, 2.0 };

    var exception = Assert.Throws<System.ArgumentException>(() => Method_id_332.Distance(point1, point2));

    Assert.Equal("Both points should have the same dimensionality", exception.Message);
}
[Fact]
void TestDistanceThrowsForFirstPointWithMoreDimensions()
{
    var point1 = new[] { 1.0, 2.0, 3.0 };
    var point2 = new[] { 1.0, 2.0 };

    var exception = Assert.Throws<System.ArgumentException>(() => Method_id_332.Distance(point1, point2));

    Assert.Equal("Both points should have the same dimensionality", exception.Message);
}
[Fact]
void TestDistanceThrowsForEmptyPoints()
{
    var point1 = new double[0];
    var point2 = new double[0];

    Assert.Throws<System.InvalidOperationException>(() => Method_id_332.Distance(point1, point2));
}
[Fact]
void TestDistanceThrowsWhenFirstPointIsNull()
{
    var point2 = new[] { 1.0 };

    Assert.Throws<System.NullReferenceException>(() => Method_id_332.Distance(null, point2));
}
[Fact]
void TestDistanceThrowsWhenSecondPointIsNull()
{
    var point1 = new[] { 1.0 };

    Assert.Throws<System.NullReferenceException>(() => Method_id_332.Distance(point1, null));
}
[Fact]
void TestDistanceReturnsPositiveInfinityForInfiniteDifference()
{
    var point1 = new[] { double.PositiveInfinity };
    var point2 = new[] { 0.0 };

    var result = Method_id_332.Distance(point1, point2);

    Assert.Equal(double.PositiveInfinity, result);
}
[Fact]
void TestDistanceReturnsNaNWhenDifferenceIsNaN()
{
    var point1 = new[] { double.NaN, 2.0 };
    var point2 = new[] { 0.0, 2.0 };

    var result = Method_id_332.Distance(point1, point2);

    Assert.True(double.IsNaN(result));
}

    }
}
