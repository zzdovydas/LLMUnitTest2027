using Xunit;

namespace focal.Tests
{
    public class Method_id_334Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DistanceDifferentLengthThrowsArgumentException() { var point1 = new double[] { 1.0, 2.0 }; var point2 = new double[] { 1.0 }; Assert.Throws<ArgumentException>(() => Method_id_334.Distance(point1, point2)); }
[Fact] public void DistanceZeroDimensionsReturnsZero() { var point1 = new double[0]; var point2 = new double[0]; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0, result); }
[Fact] public void DistanceSingleDimensionReturnsCorrectDistance() { var point1 = new double[] { 2.5 }; var point2 = new double[] { -1.5 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(4.0, result); }
[Fact] public void DistanceMultipleDimensionsReturnsCorrectDistance() { var point1 = new double[] { 1.0, 2.0, 3.0 }; var point2 = new double[] { 4.0, 2.0, 1.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(5.0, result); }
[Fact] public void DistanceWithNegativeAndPositiveNumbersReturnsCorrectDistance() { var point1 = new double[] { -1.0, 2.0, -3.0 }; var point2 = new double[] { 4.0, -2.0, 3.0 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(15.0, result); }
[Fact] public void DistanceIdenticalPointsReturnsZero() { var point1 = new double[] { 2.2, -3.3, 4.4 }; var point2 = new double[] { 2.2, -3.3, 4.4 }; var result = Method_id_334.Distance(point1, point2); Assert.Equal(0, result); }

    }
}
