using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestDifferentLengthsExceptionMessage() { var point1 = new double[] { 1.0 }; var point2 = new double[] { 1.0, 2.0 }; var ex = Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); Assert.Equal("Both points should have the same dimensionality", ex.Message); }
[Fact] public void TestSamePointsReturnsZero() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestTwoDimensionalPointsReturnsMaxDifference() { var point1 = new double[] { 1.0, 1.0 }; var point2 = new double[] { 4.0, 2.0 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] public void TestNegativeDifferencesUseAbsoluteValue() { var point1 = new double[] { 5.0, -3.0, 2.0 }; var point2 = new double[] { 1.0, 4.0, 2.5 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(7.0, result); }
[Fact] public void TestSingleDimensionPoints() { var point1 = new double[] { -2.5 }; var point2 = new double[] { 3.5 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(6.0, result); }
[Fact] public void TestEmptyArraysThrowsInvalidOperationException() { var point1 = new double[0]; var point2 = new double[0]; Assert.Throws<InvalidOperationException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestNullFirstPointThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_332.Distance(null, new double[] { 1.0 })); }

    }
}
