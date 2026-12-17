using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 1.0 }; Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); }
[Fact] public void TestDifferentLengthsExceptionMessage() { var point1 = new double[] { 1.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var ex = Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); Assert.Equal("Both points should have the same dimensionality", ex.Message); }
[Fact] public void TestEmptyArraysReturnsZero() { var point1 = new double[0]; var point2 = new double[0]; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestIdenticalPointsReturnsZero() { var point1 = new double[] { 1.5, 2.5, 3.5 }; var point2 = new double[] { 1.5, 2.5, 3.5 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestOneDimensionalPoints() { var point1 = new double[] { 5.0 }; var point2 = new double[] { 2.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] public void TestTwoDimensionalPoints() { var point1 = new double[] { 0.0, 0.0 }; var point2 = new double[] { 3.0, 4.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(7.0, result); }
[Fact] public void TestNegativeCoordinates() { var point1 = new double[] { -1.0, -2.0, -3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(12.0, result); }
[Fact] public void TestDistanceIsSymmetric() { var point1 = new double[] { 1.0, 5.0, -3.0, 8.0 }; var point2 = new double[] { 4.0, -2.0, 6.0, 0.5 }; var result1 = Method_id_334.Distance(point1, point2); var result2 = Method_id_334.Distance(point2, point1); Assert.Equal(result1, result2); Assert.Equal(27.5, result1); }
[Fact] public void TestFractionalValues() { var point1 = new double[] { 0.5, 1.25 }; var point2 = new double[] { 1.0, 0.25 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(1.5, result, 10); }
[Fact] public void TestNullFirstPointThrowsNullReferenceException() { double[] point2 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_334.Distance(null, point2)); }

    }
}
