using Xunit;

namespace focal.Tests
{
    public class Method_id_333Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DistanceDifferentDimensionsThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 3.0, 4.0, 5.0 }; Assert.Throws<ArgumentException>(() => Method_id_333.Distance(point1, point2)); }
[Fact] public void DistanceSamePointsReturnsZero() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result, 10); }
[Fact] public void DistanceOneDimensionPointsReturnsAbsoluteDifference() { var point1 = new double[] { 3.5 }; var point2 = new double[] { -1.5 }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(5.0, result, 10); }
[Fact] public void DistanceMultipleDimensionsReturnsCorrectValue() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 6.0, 8.0 }; var expected = Math.Sqrt(Math.Pow(1.0 - 4.0, 2) + Math.Pow(2.0 - 6.0, 2) + Math.Pow(3.0 - 8.0, 2)); var result = Method_id_333.Distance(point1, point2); Assert.Equal(expected, result, 10); }
[Fact] public void DistanceZeroLengthArraysReturnsZero() { var point1 = new double[] { }; var point2 = new double[] { }; var result = Method_id_333.Distance(point1, point2); Assert.Equal(0.0, result, 10); }

    }
}
