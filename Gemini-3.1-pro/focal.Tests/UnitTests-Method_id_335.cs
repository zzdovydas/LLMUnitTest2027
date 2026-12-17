using Xunit;

namespace focal.Tests
{
    public class Method_id_335Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void DistanceThrowsArgumentExceptionWhenOrderIsLessThanOne()
{
    double[] point1 = new double[] { 1.0, 2.0 };
    double[] point2 = new double[] { 3.0, 4.0 };
    int order = 0;
    Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order));
}
[Fact]
public void DistanceThrowsArgumentExceptionWhenDimensionalitiesDiffer()
{
    double[] point1 = new double[] { 1.0, 2.0 };
    double[] point2 = new double[] { 3.0 };
    int order = 1;
    Assert.Throws<ArgumentException>(() => Method_id_335.Distance(point1, point2, order));
}
[Fact]
public void DistanceReturnsCorrectValueForOrderOne()
{
    double[] point1 = new double[] { 1.0, 2.5 };
    double[] point2 = new double[] { 3.0, 4.5 };
    int order = 1;
    double result = Method_id_335.Distance(point1, point2, order);
    Assert.Equal(4.0, result, 5);
}
[Fact]
public void DistanceReturnsCorrectValueForOrderTwo()
{
    double[] point1 = new double[] { 0.0, 0.0 };
    double[] point2 = new double[] { 3.0, 4.0 };
    int order = 2;
    double result = Method_id_335.Distance(point1, point2, order);
    Assert.Equal(5.0, result, 5);
}
[Fact]
public void DistanceReturnsCorrectValueForOrderThree()
{
    double[] point1 = new double[] { 1.0, 2.0 };
    double[] point2 = new double[] { 4.0, 5.0 };
    int order = 3;
    double result = Method_id_335.Distance(point1, point2, order);
    Assert.Equal(Math.Pow(54, 1.0 / 3.0), result, 5);
}
[Fact]
public void DistanceReturnsZeroForIdenticalPoints()
{
    double[] point1 = new double[] { 1.5, 2.5, 3.5 };
    double[] point2 = new double[] { 1.5, 2.5, 3.5 };
    int order = 2;
    double result = Method_id_335.Distance(point1, point2, order);
    Assert.Equal(0.0, result, 5);
}
[Fact]
public void DistanceReturnsZeroForEmptyArrays()
{
    double[] point1 = new double[0];
    double[] point2 = new double[0];
    int order = 2;
    double result = Method_id_335.Distance(point1, point2, order);
    Assert.Equal(0.0, result, 5);
}

    }
}
