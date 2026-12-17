using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DistanceOrderLessThanOneThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 3.0, 4.0 }; Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 0)); }
[Fact] public void DistanceDifferentDimensionsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 3.0 }; Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, 2)); }
[Fact] public void DistanceValidInputOrderOneReturnsManhattanDistance() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 4.0, 6.0 }; var result = Method_id_335.Distance(point1, point2, 1); Assert.Equal(7, result, 10); }
[Fact] public void DistanceValidInputOrderTwoReturnsEuclideanDistance() { var point1 = new double[] { 3.0, 4.0 }; var point2 = new double[] { 0.0, 0.0 }; var result = Method_id_335.Distance(point1, point2, 2); Assert.Equal(5, result, 10); }
[Fact] public void DistanceZeroDifferenceReturnsZero() { var point1 = new double[] { 5.5, -2.3, 8.1 }; var point2 = new double[] { 5.5, -2.3, 8.1 }; var result = Method_id_335.Distance(point1, point2, 3); Assert.Equal(0, result, 10); }
[Fact] public void DistanceLargeOrderApproachesChebyshev() { var point1 = new double[] { 1.0, 10.0 }; var point2 = new double[] { 4.0, 18.0 }; var resultPower10 = Method_id_335.Distance(point1, point2, 10); Assert.True(resultPower10 > 8 && resultPower10 < 8.5); }

    }
}
