using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroOrderThrowsArgumentException()
{
    var point1 = new double[] { 1.0, 2.0 };
    var point2 = new double[] { 1.0, 2.0 };
    var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 0));
    Assert.Equal("The order must be greater than or equal to 1.", exception.Message);
}
[Fact]
void TestNegativeOrderThrowsArgumentException()
{
    var point1 = new double[] { 1.0 };
    var point2 = new double[] { 1.0 };
    var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, -1));
    Assert.Equal("The order must be greater than or equal to 1.", exception.Message);
}
[Fact]
void TestMismatchedDimensionsThrowsArgumentException()
{
    var point1 = new double[] { 1.0, 2.0 };
    var point2 = new double[] { 1.0 };
    var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 1));
    Assert.Equal("Both points should have the same dimensionality", exception.Message);
}
[Fact]
void TestNullFirstPointThrowsNullReferenceException()
{
    var point1 = (double[])null;
    var point2 = new double[] { 1.0 };
    var exception = Assert.Throws<NullReferenceException>(() => Method_id_335.Distance(point1, point2, 1));
    Assert.NotNull(exception);
}
[Fact]
void TestNullSecondPointThrowsNullReferenceException()
{
    var point1 = new double[] { 1.0 };
    var point2 = (double[])null;
    var exception = Assert.Throws<NullReferenceException>(() => Method_id_335.Distance(point1, point2, 1));
    Assert.NotNull(exception);
}
[Fact]
void TestEmptyPointsReturnZero()
{
    var point1 = new double[] { };
    var point2 = new double[] { };
    var actual = Method_id_335.Distance(point1, point2, 2);
    Assert.Equal(0.0, actual);
}
[Fact]
void TestManhattanDistanceReturnsExpectedValue()
{
    var point1 = new double[] { -1.0, 2.0, -3.0 };
    var point2 = new double[] { 4.0, -2.0, 1.0 };
    var actual = Method_id_335.Distance(point1, point2, 1);
    Assert.Equal(13.0, actual);
}
[Fact]
void TestEuclideanDistanceReturnsExpectedValue()
{
    var point1 = new double[] { 0.0, 0.0 };
    var point2 = new double[] { 3.0, 4.0 };
    var actual = Method_id_335.Distance(point1, point2, 2);
    Assert.Equal(5.0, actual);
}
[Fact]
void TestHigherOrderDistanceReturnsExpectedValue()
{
    var point1 = new double[] { 0.0, 0.0 };
    var point2 = new double[] { 1.0, 2.0 };
    var actual = Method_id_335.Distance(point1, point2, 3);
    Assert.Equal(2.080083823051904, actual, 12);
}
[Fact]
void TestIdenticalPointsReturnZero()
{
    var point1 = new double[] { 5.0, -7.0, 2.5 };
    var point2 = new double[] { 5.0, -7.0, 2.5 };
    var actual = Method_id_335.Distance(point1, point2, 4);
    Assert.Equal(0.0, actual);
}

    }
}
