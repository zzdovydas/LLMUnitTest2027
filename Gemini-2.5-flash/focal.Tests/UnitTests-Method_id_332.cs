using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentDimensionalityThrowsArgumentException() { Arrange: double[] point1 = {1.0, 2.0}; double[] point2 = {1.0}; Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestEmptyPointsThrowsInvalidOperationException() { Arrange: double[] point1 = {}; double[] point2 = {}; Assert.Throws<InvalidOperationException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void TestIdenticalPointsReturnsZero() { Arrange: double[] point1 = {1.0, 2.0, 3.0}; double[] point2 = {1.0, 2.0, 3.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(0.0, distance); }
[Fact] public void TestPositiveValuesCorrectDistance() { Arrange: double[] point1 = {1.0, 2.0, 3.0}; double[] point2 = {4.0, 5.0, 6.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(3.0, distance); }
[Fact] public void TestNegativeValuesCorrectDistance() { Arrange: double[] point1 = {-1.0, -2.0, -3.0}; double[] point2 = {-4.0, -5.0, -6.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(3.0, distance); }
[Fact] public void TestMixedValuesCorrectDistance() { Arrange: double[] point1 = {1.0, -2.0, 3.0}; double[] point2 = {-4.0, 5.0, -6.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(9.0, distance); }
[Fact] public void TestOneDimensionalPoints() { Arrange: double[] point1 = {5.0}; double[] point2 = {1.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(4.0, distance); }
[Fact] public void TestMaxDifferenceAtStart() { Arrange: double[] point1 = {10.0, 1.0, 1.0}; double[] point2 = {1.0, 1.0, 1.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(9.0, distance); }
[Fact] public void TestMaxDifferenceInMiddle() { Arrange: double[] point1 = {1.0, 10.0, 1.0}; double[] point2 = {1.0, 1.0, 1.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(9.0, distance); }
[Fact] public void TestMaxDifferenceAtEnd() { Arrange: double[] point1 = {1.0, 1.0, 10.0}; double[] point2 = {1.0, 1.0, 1.0}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(9.0, distance); }
[Fact] public void TestFloatingPointValues() { Arrange: double[] point1 = {0.1, 0.2}; double[] point2 = {0.11, 0.22}; Act: double distance = Method_id_332.Distance(point1, point2); Assert: Assert.Equal(0.02, distance, 2); }

    }
}
