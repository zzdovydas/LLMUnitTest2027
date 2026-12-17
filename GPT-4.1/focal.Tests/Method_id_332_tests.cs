using Xunit;

namespace focal.Tests
{
    public class Method_id_332Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DistanceThrowsArgumentExceptionForDifferentLengths() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 3.0 }; Assert.Throws<ArgumentException>(() => Method_id_332.Distance(point1, point2)); }
[Fact] public void DistanceReturnsZeroForIdenticalPoints() { var point1 = new double[] { 2.5, 4.0, 1.1 }; var point2 = new double[] { 2.5, 4.0, 1.1 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(0, result); }
[Fact] public void DistanceReturnsCorrectResultForPositiveCoordinates() { var point1 = new double[] { 1.0, 5.0, 3.0 }; var point2 = new double[] { 2.0, 8.0, 1.0 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] public void DistanceReturnsCorrectResultForNegativeCoordinates() { var point1 = new double[] { -1.0, -5.0, -3.0 }; var point2 = new double[] { -2.0, -8.0, -1.0 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(3.0, result); }
[Fact] public void DistanceReturnsCorrectResultWithMixedSigns() { var point1 = new double[] { -4.0, 7.0, 0.0 }; var point2 = new double[] { 1.0, -2.0, 0.0 }; var result = Method_id_332.Distance(point1, point2); Assert.Equal(9.0, result); }
[Fact] public void DistanceWithEmptyArraysReturnsZero() { var point1 = new double[0]; var point2 = new double[0]; var result = Method_id_332.Distance(point1, point2); Assert.Equal(0, result); }

    }
}
