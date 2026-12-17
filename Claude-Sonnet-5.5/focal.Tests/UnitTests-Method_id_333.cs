using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestDifferentDimensionsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var ex = Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); Assert.Equal("Both points should have the same dimensionality", ex.Message); }
[Fact] void TestSamePointsReturnsZero() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] void TestTwoDimensionalPointsReturnsCorrectDistance() { var point1 = new double[] { 0.0, 0.0 }; var point2 = new double[] { 3.0, 4.0 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] void TestEmptyArraysReturnsZero() { var point1 = new double[0]; var point2 = new double[0]; var result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] void TestNegativeCoordinatesReturnsCorrectDistance() { var point1 = new double[] { -1.0, -2.0, -3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(Math.Sqrt(56.0), result, 10); }
[Fact] void TestOneDimensionalPointsReturnsAbsoluteDifference() { var point1 = new double[] { 7.5 }; var point2 = new double[] { 2.5 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] void TestNullFirstPointThrowsNullReferenceException() { var point2 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(null, point2)); }
[Fact] void TestNullSecondPointThrowsNullReferenceException() { var point1 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, null)); }

    }
}
