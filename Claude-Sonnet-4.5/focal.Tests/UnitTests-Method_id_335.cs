using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestOrderLessThanOneThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 5.0, 6.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 0)); Assert.Equal("The order must be greater than or equal to 1.", exception.Message); }
[Fact] internal void TestOrderZeroThrowsArgumentException() { var point1 = new double[] { 0.0 }; var point2 = new double[] { 1.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 0)); Assert.Equal("The order must be greater than or equal to 1.", exception.Message); }
[Fact] internal void TestNegativeOrderThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 3.0, 4.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, -5)); Assert.Equal("The order must be greater than or equal to 1.", exception.Message); }
[Fact] internal void TestDifferentDimensionalityThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 5.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 2)); Assert.Equal("Both points should have the same dimensionality", exception.Message); }
[Fact] internal void TestEmptyPointsDifferentLengthsThrowsArgumentException() { var point1 = new double[] { }; var point2 = new double[] { 1.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 1)); Assert.Equal("Both points should have the same dimensionality", exception.Message); }
[Fact] internal void TestManhattanDistanceOrder1() { var point1 = new double[] { 0.0, 0.0 }; var point2 = new double[] { 3.0, 4.0 }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(7.0, result, 10); }
[Fact] internal void TestEuclideanDistanceOrder2() { var point1 = new double[] { 0.0, 0.0 }; var point2 = new double[] { 3.0, 4.0 }; var result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestChebyshevDistanceHighOrder() { var point1 = new double[] { 0.0, 0.0 }; var point2 = new double[] { 3.0, 4.0 }; var result = Method_id_335.Distance(point1, point2, 1000); Assert.Equal(4.0, result, 5); }
[Fact] internal void TestSamePointsReturnsZero() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(0.0, result, 10); }
[Fact] internal void TestEmptyPointsReturnsZero() { var point1 = new double[] { }; var point2 = new double[] { }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(0.0, result, 10); }
[Fact] internal void TestOneDimensionalPoints() { var point1 = new double[] { 5.0 }; var point2 = new double[] { 2.0 }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(3.0, result, 10); }
[Fact] internal void TestNegativeCoordinates() { var point1 = new double[] { -1.0, -2.0 }; var point2 = new double[] { 2.0, 3.0 }; var result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(Math.Sqrt(34.0), result, 10); }
[Fact] internal void TestThreeDimensionalPointsOrder3() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 6.0, 8.0 }; var result = Method_id_335.Distance(point1, point2, 3); Assert.Equal(Math.Pow(3.0 * 3.0 * 3.0 + 4.0 * 4.0 * 4.0 + 5.0 * 5.0 * 5.0, 1.0 / 3.0), result, 10); }
[Fact] internal void TestHighDimensionalPoints() { var point1 = new double[] { 1.0, 2.0, 3.0, 4.0, 5.0 }; var point2 = new double[] { 5.0, 4.0, 3.0, 2.0, 1.0 }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(16.0, result, 10); }
[Fact] internal void TestOrderOne() { var point1 = new double[] { 1.0, 1.0 }; var point2 = new double[] { 2.0, 2.0 }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(2.0, result, 10); }
[Fact] internal void TestMixedPositiveNegativeCoordinates() { var point1 = new double[] { -3.0, 4.0, -5.0 }; var point2 = new double[] { 3.0, -4.0, 5.0 }; var result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(Math.Sqrt(6.0 * 6.0 + 8.0 * 8.0 + 10.0 * 10.0), result, 10); }

    }
}
