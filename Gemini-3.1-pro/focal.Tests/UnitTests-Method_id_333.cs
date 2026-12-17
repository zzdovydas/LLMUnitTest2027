using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentDimensionalityThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 1.0 }; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] public void TestEmptyPointsReturnsZero() { double[] point1 = new double[0]; double[] point2 = new double[0]; double result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestTwoDimensionalPointsReturnsCorrectDistance() { double[] point1 = new double[] { 0.0, 0.0 }; double[] point2 = new double[] { 3.0, 4.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestThreeDimensionalPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.0, 2.0, 2.0 }; double[] point2 = new double[] { 1.0, 5.0, 6.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestNegativeCoordinatesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, -2.0 }; double[] point2 = new double[] { -4.0, -6.0 }; double result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestNullPointThrowsNullReferenceException() { double[] point1 = null; double[] point2 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, point2)); }

    }
}
