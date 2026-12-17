using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualDimensionPointsReturnsCorrectDistance() { double[] point1 = new double[] { 0, 0, 0 }; double[] point2 = new double[] { 3, 4, 0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestSingleDimensionPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0 }; double[] point2 = new double[] { 4.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(3.0, result, 10); }
[Fact] internal void TestTwoDimensionPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 4.0, 6.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestIdenticalPointsReturnsZero() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 1.0, 2.0, 3.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result, 10); }
[Fact] internal void TestNegativeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, -1.0 }; double[] point2 = new double[] { 2.0, 3.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestDifferentDimensionsThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 1.0, 2.0 }; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] internal void TestFirstPointLongerThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0, 3.0, 4.0 }; double[] point2 = new double[] { 1.0, 2.0 }; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] internal void TestSecondPointLongerThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 1.0, 2.0, 3.0, 4.0 }; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] internal void TestEmptyArraysReturnsZero() { double[] point1 = new double[] { }; double[] point2 = new double[] { }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result, 10); }
[Fact] internal void TestHighDimensionalPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0, 2.0, 3.0, 4.0, 5.0 }; double[] point2 = new double[] { 5.0, 4.0, 3.0, 2.0, 1.0 }; double result = Method_id_333.Distance(point1, point2); double expected = Math.Sqrt(16 + 4 + 0 + 4 + 16); Assert.Equal(expected, result, 10); }
[Fact] internal void TestLargeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { 1000000.0, 2000000.0 }; double[] point2 = new double[] { 1000003.0, 2000004.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] internal void TestDecimalValuesReturnsCorrectDistance() { double[] point1 = new double[] { 0.5, 0.5 }; double[] point2 = new double[] { 1.5, 1.5 }; double result = Method_id_333.Distance(point1, point2); double expected = Math.Sqrt(2.0); Assert.Equal(expected, result, 10); }

    }
}
