using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualDimensionsReturnsCorrectDistance() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 6.0, 8.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(12.0, result); }
[Fact] internal void TestDifferentDimensionsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); }
[Fact] internal void TestEmptyArraysReturnsZero() { var point1 = new double[] { }; var point2 = new double[] { }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] internal void TestSingleDimensionReturnsCorrectDistance() { var point1 = new double[] { 5.0 }; var point2 = new double[] { 2.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] internal void TestNegativeCoordinatesReturnsCorrectDistance() { var point1 = new double[] { -1.0, -2.0 }; var point2 = new double[] { 1.0, 2.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(6.0, result); }
[Fact] internal void TestIdenticalPointsReturnsZero() { var point1 = new double[] { 3.0, 4.0, 5.0 }; var point2 = new double[] { 3.0, 4.0, 5.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] internal void TestMixedPositiveNegativeCoordinates() { var point1 = new double[] { -5.0, 10.0, -3.0 }; var point2 = new double[] { 2.0, -8.0, 4.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(32.0, result); }
[Fact] internal void TestZeroCoordinatesReturnsCorrectDistance() { var point1 = new double[] { 0.0, 0.0, 0.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(6.0, result); }
[Fact] internal void TestDecimalValuesReturnsCorrectDistance() { var point1 = new double[] { 1.5, 2.7 }; var point2 = new double[] { 3.2, 4.1 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(3.1, result, 10); }
[Fact] internal void TestLargeDimensionalityReturnsCorrectDistance() { var point1 = new double[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0 }; var point2 = new double[] { 10.0, 9.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 1.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(50.0, result); }

    }
}
