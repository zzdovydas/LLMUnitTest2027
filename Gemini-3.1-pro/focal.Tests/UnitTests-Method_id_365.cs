using Xunit;

namespace focal.Tests
{
    public class Method_id_365Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestInitializeDistanceArrayBothZeroSizesReturnsSingleElementMatrix()
{
    int leftSize = 0;
    int rightSize = 0;

    var result = Method_id_365.InitializeDistanceArray(leftSize, rightSize);

    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
}
[Fact]
public void TestInitializeDistanceArrayLeftSizeZeroReturnsCorrectMatrix()
{
    int leftSize = 0;
    int rightSize = 3;

    var result = Method_id_365.InitializeDistanceArray(leftSize, rightSize);

    Assert.Equal(1, result.GetLength(0));
    Assert.Equal(4, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[0, 1]);
    Assert.Equal(2, result[0, 2]);
    Assert.Equal(3, result[0, 3]);
}
[Fact]
public void TestInitializeDistanceArrayRightSizeZeroReturnsCorrectMatrix()
{
    int leftSize = 3;
    int rightSize = 0;

    var result = Method_id_365.InitializeDistanceArray(leftSize, rightSize);

    Assert.Equal(4, result.GetLength(0));
    Assert.Equal(1, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[1, 0]);
    Assert.Equal(2, result[2, 0]);
    Assert.Equal(3, result[3, 0]);
}
[Fact]
public void TestInitializeDistanceArrayBothSizesGreaterThanZeroReturnsCorrectMatrix()
{
    int leftSize = 2;
    int rightSize = 2;

    var result = Method_id_365.InitializeDistanceArray(leftSize, rightSize);

    Assert.Equal(3, result.GetLength(0));
    Assert.Equal(3, result.GetLength(1));
    Assert.Equal(0, result[0, 0]);
    Assert.Equal(1, result[1, 0]);
    Assert.Equal(2, result[2, 0]);
    Assert.Equal(1, result[0, 1]);
    Assert.Equal(2, result[0, 2]);
    Assert.Equal(0, result[1, 1]);
    Assert.Equal(0, result[1, 2]);
    Assert.Equal(0, result[2, 1]);
    Assert.Equal(0, result[2, 2]);
}

    }
}
