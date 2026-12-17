using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentDimensionalityThrowsArgumentException() { double[] point1 = new double[] { 1.0, 2.0 }; double[] point2 = new double[] { 1.0 }; Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); }
[Fact] public void TestValidPointsReturnsCorrectDistance() { double[] point1 = new double[] { 1.5, 2.5, 3.5 }; double[] point2 = new double[] { 0.5, 3.5, 1.0 }; double result = Method_id_334.Distance(point1, point2); Assert.Equal(4.5, result); }
[Fact] public void TestEmptyArraysReturnsZero() { double[] point1 = new double[0]; double[] point2 = new double[0]; double result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestNegativeValuesReturnsCorrectDistance() { double[] point1 = new double[] { -1.0, -2.0 }; double[] point2 = new double[] { -3.0, 1.0 }; double result = Method_id_334.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestNullPointThrowsNullReferenceException() { double[] point1 = null; double[] point2 = new double[] { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_334.Distance(point1, point2)); }

    }
}
