using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0)] [InlineData(-1)] [InlineData(-10)] void TestOrderLessThanOneThrowsArgumentException(int order) { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 3.0, 4.0 }; Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order)); }
[Fact] void TestDifferentDimensionsThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 1.0, 2.0 }; Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 2)); }
[Fact] void TestOrderOneReturnsManhattanDistance() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 4.0, 0.0, 3.0 }; double result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(5.0, result, 10); }
[Fact] void TestOrderTwoReturnsEuclideanDistance() { double[] point1 = new double[] { 0.0, 0.0 }; double[] point2 = new double[] { 3.0, 4.0 }; double result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(5.0, result, 10); }
[Fact] void TestOrderThreeReturnsExpectedDistance() { double[] point1 = new double[] { 1.0, 1.0 }; double[] point2 = new double[] { 3.0, 3.0 }; double result = Method_id_335.Distance(point1, point2, 3); Assert.Equal(Math.Pow(16.0, 1.0 / 3.0), result, 10); }
[Fact] void TestIdenticalPointsReturnsZero() { double[] point1 = new double[] { 1.5, -2.5, 3.0 }; double[] point2 = new double[] { 1.5, -2.5, 3.0 }; double result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(0.0, result, 10); }
[Fact] void TestEmptyPointsReturnsZero() { double[] point1 = new double[0]; double[] point2 = new double[0]; double result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(0.0, result, 10); }
[Fact] void TestNegativeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, -2.0 }; double[] point2 = new double[] { -4.0, -6.0 }; double result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(5.0, result, 10); }

    }
}
