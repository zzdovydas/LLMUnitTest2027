using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Theory][InlineData(0)][InlineData(-1)]public void TestOrderLessThanOneThrowsArgumentException(int order){double[] point1 = {1.0, 2.0};double[] point2 = {3.0, 4.0};var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order));Assert.Contains("The order must be greater than or equal to 1.", exception.Message);}
[Fact]public void TestPointLengthsDifferThrowsArgumentException(){double[] point1 = {1.0, 2.0, 3.0};double[] point2 = {4.0, 5.0};int order = 2;var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order));Assert.Contains("Both points should have the same dimensionality", exception.Message);}
[Fact]public void TestPointLengthsDifferThrowsArgumentExceptionOtherWay(){double[] point1 = {1.0, 2.0};double[] point2 = {3.0, 4.0, 5.0};int order = 2;var exception = Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order));Assert.Contains("Both points should have the same dimensionality", exception.Message);}
[Fact]public void TestPoint1NullThrowsNullReferenceException(){double[] point1 = null;double[] point2 = {1.0, 2.0};int order = 2;Assert.Throws<NullReferenceException>(() => Method_id_335.Distance(point1, point2, order));}
[Fact]public void TestPoint2NullThrowsNullReferenceException(){double[] point1 = {1.0, 2.0};double[] point2 = null;int order = 2;Assert.Throws<NullReferenceException>(() => Method_id_335.Distance(point1, point2, order));}
[Fact]public void TestBothPointsNullThrowsNullReferenceException(){double[] point1 = null;double[] point2 = null;int order = 2;Assert.Throws<NullReferenceException>(() => Method_id_335.Distance(point1, point2, order));}
[Theory][InlineData(new double[] {0.0, 0.0, 0.0}, new double[] {0.0, 0.0, 0.0}, 2, 0.0)][InlineData(new double[] {5.0, 10.0, -2.0}, new double[] {5.0, 10.0, -2.0}, 3, 0.0)][InlineData(new double[] {1.23, 4.56}, new double[] {1.23, 4.56}, 1, 0.0)]public void TestSamePointsReturnsZero(double[] point1, double[] point2, int order, double expectedDistance){double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestEuclideanDistanceSimple(){double[] point1 = {0.0, 0.0};double[] point2 = {3.0, 4.0};int order = 2;double expectedDistance = 5.0;double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestEuclideanDistanceWithNegativeCoordinates(){double[] point1 = {-1.0, -1.0};double[] point2 = {1.0, 1.0};int order = 2;double expectedDistance = Math.Sqrt(Math.Pow(Math.Abs(-1.0 - 1.0), 2) + Math.Pow(Math.Abs(-1.0 - 1.0), 2));double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestEuclideanDistanceWithDecimalCoordinates(){double[] point1 = {0.5, 0.5};double[] point2 = {1.5, 2.5};int order = 2;double expectedDistance = Math.Sqrt(Math.Pow(Math.Abs(0.5 - 1.5), 2) + Math.Pow(Math.Abs(0.5 - 2.5), 2));double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestManhattanDistanceSimple(){double[] point1 = {0.0, 0.0};double[] point2 = {3.0, 4.0};int order = 1;double expectedDistance = 7.0;double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestManhattanDistanceWithNegativeCoordinates(){double[] point1 = {-1.0, -1.0};double[] point2 = {1.0, 1.0};int order = 1;double expectedDistance = Math.Abs(-1.0 - 1.0) + Math.Abs(-1.0 - 1.0);double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestManhattanDistanceWithDecimalCoordinates(){double[] point1 = {0.5, 0.5};double[] point2 = {1.5, 2.5};int order = 1;double expectedDistance = Math.Abs(0.5 - 1.5) + Math.Abs(0.5 - 2.5);double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestHigherOrderDistance(){double[] point1 = {0.0, 0.0};double[] point2 = {2.0, 2.0};int order = 3;double expectedDistance = Math.Pow(Math.Pow(2.0, 3) + Math.Pow(2.0, 3), 1.0 / 3.0);double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestSingleDimensionalPointsEuclidean(){double[] point1 = {5.0};double[] point2 = {10.0};int order = 2;double expectedDistance = 5.0;double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestSingleDimensionalPointsManhattan(){double[] point1 = {5.0};double[] point2 = {10.0};int order = 1;double expectedDistance = 5.0;double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(expectedDistance, actualDistance, 8);}
[Fact]public void TestEmptyPointsReturnsZero(){double[] point1 = {};double[] point2 = {};int order = 5;double actualDistance = Method_id_335.Distance(point1, point2, order);Assert.Equal(0.0, actualDistance, 8);}

    }
}
