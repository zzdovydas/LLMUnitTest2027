using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentDimensionsThrowsArgumentException() { double[] point1 = {1.0}; double[] point2 = {1.0, 2.0}; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] public void TestIdenticalPointsReturnsZero() { double[] point1 = {1.0, 2.0, 3.0}; double[] point2 = {1.0, 2.0, 3.0}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestOneDimensionalPointsCalculatesCorrectly() { double[] point1 = {0.0}; double[] point2 = {5.0}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestTwoDimensionalPointsCalculatesCorrectly() { double[] point1 = {0.0, 0.0}; double[] point2 = {3.0, 4.0}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestMultiDimensionalPointsCalculatesCorrectly() { double[] point1 = {1.0, 1.0, 1.0, 1.0}; double[] point2 = {2.0, 2.0, 2.0, 2.0}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(Math.Sqrt(4.0), result); }
[Fact] public void TestPointsWithNegativeCoordinatesCalculatesCorrectly() { double[] point1 = {-1.0, -1.0}; double[] point2 = {1.0, 1.0}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(Math.Sqrt(8.0), result); }
[Fact] public void TestEmptyArraysReturnsZero() { double[] point1 = new double[0]; double[] point2 = new double[0]; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestPointsWithDecimalCoordinates() { double[] point1 = {0.1, 0.2}; double[] point2 = {0.4, 0.6}; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.5, result, 5); }
[Fact] public void TestNullFirstPointThrowsNullReferenceException() { double[] point1 = null; double[] point2 = {1.0}; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] public void TestNullSecondPointThrowsNullReferenceException() { double[] point1 = {1.0}; double[] point2 = null; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, point2)); }

    }
}
