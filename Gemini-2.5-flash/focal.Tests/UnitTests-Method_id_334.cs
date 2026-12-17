using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthThrowsArgumentException() { double[] point1 = {1.0}; double[] point2 = {1.0, 2.0}; Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); }
[Fact] public void TestEmptyArraysReturnsZero() { double[] point1 = {}; double[] point2 = {}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestSingleDimensionSameValuesReturnsZero() { double[] point1 = {5.0}; double[] point2 = {5.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(0.0, result); }
[Fact] public void TestSingleDimensionDifferentValuesReturnsAbsoluteDifference() { double[] point1 = {2.0}; double[] point2 = {7.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void TestMultiDimensionPositiveDifferencesCorrectlyCalculated() { double[] point1 = {1.0, 2.0, 3.0}; double[] point2 = {4.0, 5.0, 6.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(9.0, result); }
[Fact] public void TestMultiDimensionNegativeDifferencesCorrectlyCalculated() { double[] point1 = {4.0, 5.0, 6.0}; double[] point2 = {1.0, 2.0, 3.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(9.0, result); }
[Fact] public void TestMultiDimensionMixedDifferencesCorrectlyCalculated() { double[] point1 = {1.0, 5.0, 3.0}; double[] point2 = {4.0, 2.0, 3.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(6.0, result); }
[Fact] public void TestLargeNumbersReturnsCorrectDistance() { double[] point1 = {1000000.0, 2000000.0}; double[] point2 = {1000001.0, 2000002.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] public void TestSmallNumbersReturnsCorrectDistance() { double[] point1 = {0.000001, 0.000002}; double[] point2 = {0.000003, 0.000005}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(0.000005, result, 6); }
[Fact] public void TestContainsZeroValues() { double[] point1 = {0.0, 0.0, 0.0}; double[] point2 = {1.0, -2.0, 3.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(6.0, result); }
[Fact] public void TestContainsNegativeValues() { double[] point1 = {-1.0, -2.0, -3.0}; double[] point2 = {-4.0, -5.0, -6.0}; double result = Method_id_334.Distance(point1, point2); Assert.Equal(9.0, result); }
[Fact] public void TestNullFirstPointThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_334.Distance(null, new double[]{1.0})); }
[Fact] public void TestNullSecondPointThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_334.Distance(new double[]{1.0}, null)); }

    }
}
