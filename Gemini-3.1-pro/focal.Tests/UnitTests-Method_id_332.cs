using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDistanceDifferentDimensionsThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 1.0 }; Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestDistanceEqualDimensionsReturnsMaxDifference() { double[] point1 = new double[] { 1.0, 2.0, 3.0 }; double[] point2 = new double[] { 4.0, 1.0, 7.0 }; double expected = 4.0; double actual = Method_id_332.Distance(point1, point2); Assert.Equal(expected, actual); }
[Fact] public void TestDistanceNegativeValuesReturnsMaxDifference() { double[] point1 = new double[] { -1.5, -2.5 }; double[] point2 = new double[] { 1.5, -5.0 }; double expected = 3.0; double actual = Method_id_332.Distance(point1, point2); Assert.Equal(expected, actual); }
[Fact] public void TestDistanceEmptyArraysThrowsInvalidOperationException() { double[] point1 = new double[0]; double[] point2 = new double[0]; Assert.Throws<InvalidOperationException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestDistanceNullPoint1ThrowsNullReferenceException() { double[] point1 = null; double[] point2 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestDistanceIdenticalPointsReturnsZero() { double[] point1 = new double[] { 2.5, 4.1 }; double[] point2 = new double[] { 2.5, 4.1 }; double expected = 0.0; double actual = Method_id_332.Distance(point1, point2); Assert.Equal(expected, actual); }

    }
}
