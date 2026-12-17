using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DistanceWithMismatchedDimensionsThrowsArgumentException() { double[] point1 = { 1.0, 2.0 }; double[] point2 = { 1.0 }; var exception = Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); Assert.Equal("Both points should have the same dimensionality", exception.Message); }
[Fact] public void DistanceForEmptyPointsReturnsZero() { double[] point1 = { }; double[] point2 = { }; double actual = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, actual); }
[Fact] public void DistanceForIdenticalPointsReturnsZero() { double[] point1 = { -3.0, 0.0, 7.5 }; double[] point2 = { -3.0, 0.0, 7.5 }; double actual = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, actual); }
[Fact] public void DistanceForOneDimensionalPointsReturnsAbsoluteDifference() { double[] point1 = { -4.0 }; double[] point2 = { 3.0 }; double actual = Method_id_333.Distance(point1, point2); Assert.Equal(7.0, actual); }
[Fact] public void DistanceForMultidimensionalPointsReturnsEuclideanDistance() { double[] point1 = { 1.0, 2.0, 3.0 }; double[] point2 = { 4.0, 6.0, 3.0 }; double actual = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, actual); }
[Fact] public void DistanceForNegativeCoordinatesReturnsEuclideanDistance() { double[] point1 = { -1.0, -2.0 }; double[] point2 = { 2.0, 2.0 }; double actual = Method_id_333.Distance(point1, point2); Assert.Equal(Math.Sqrt(25.0), actual); }
[Fact] public void DistanceWithNullFirstPointThrowsNullReferenceException() { double[] point1 = null; double[] point2 = { 1.0 }; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] public void DistanceWithNullSecondPointThrowsNullReferenceException() { double[] point1 = { 1.0 }; double[] point2 = null; Assert.Throws<NullReferenceException>(() => Method_id_333.Distance(point1, point2)); }

    }
}
