using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualDimensionalityPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 4.0, 6.0, 2.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(4.0, result); }
[Fact] internal void TestDifferentDimensionalityPointsThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 4.0, 6.0 }; Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] internal void TestEmptyArraysReturnsCorrectDistance() { double[] point1 = new double[] { }; double[] point2 = new double[] { }; Assert.Throws<InvalidOperationException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] internal void TestSingleDimensionPointsReturnsCorrectDistance() { double[] point1 = new double[] { 5.0 }; double[] point2 = new double[] { 2.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] internal void TestIdenticalPointsReturnsZero() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 1.0, 2.0, 3.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] internal void TestNegativeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, -2.0, -3.0 }; double[] point2 = new double[] { -4.0, -6.0, -2.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(4.0, result); }
[Fact] internal void TestMixedPositiveNegativeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, 2.0, -3.0 }; double[] point2 = new double[] { 4.0, -6.0, 2.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(8.0, result); }
[Fact] internal void TestTwoDimensionalPointsReturnsCorrectDistance() { double[] point1 = new double[] { 0.0, 0.0 }; double[] point2 = new double[] { 3.0, 4.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(4.0, result); }
[Fact] internal void TestLargeDimensionalityPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0 }; double[] point2 = new double[] { 10.0, 9.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 1.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(9.0, result); }
[Fact] internal void TestZeroCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { 0.0, 0.0, 0.0 }; double[] point2 = new double[] { 5.0, 3.0, 7.0 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(7.0, result); }
[Fact] internal void TestDecimalValuesReturnsCorrectDistance() { double[] point1 = new double[] { 1.5, 2.7, 3.3 }; double[] point2 = new double[] { 4.2, 6.1, 2.8 }; double result = Method_id_332.Distance(point1, point2); Assert.Equal(3.4, result, 5); }

    }
}
