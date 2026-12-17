using Xunit;

namespace focal.Tests
{
    public class Method_id_328Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullGraphThrowsNullReferenceException()
{
    float[,] adjacency = null;
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    Assert.Throws<System.NullReferenceException>(act);
}
[Fact]
void TestNonsquareMatrixThrowsArgumentException()
{
    var adjacency = new float[2, 3];
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Assert.Throws<System.ArgumentException>(act);
    Assert.Equal("Matrix must be square!", exception.Message);
}
[Fact]
void TestAsymmetricMatrixThrowsArgumentException()
{
    var adjacency = new float[,] { { 0f, 1f }, { 0f, 0f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Assert.Throws<System.ArgumentException>(act);
    Assert.Equal("Matrix must be symmetric!", exception.Message);
}
[Fact]
void TestSymmetricMatrixDoesNotThrow()
{
    var adjacency = new float[,] { { 0f, 1.5f, -2f }, { 1.5f, 0f, 3f }, { -2f, 3f, 0f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Xunit.Record.Exception(act);
    Assert.Null(exception);
}
[Fact]
void TestEmptySquareMatrixDoesNotThrow()
{
    var adjacency = new float[0, 0];
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Xunit.Record.Exception(act);
    Assert.Null(exception);
}
[Fact]
void TestSingleElementMatrixDoesNotThrow()
{
    var adjacency = new float[,] { { 7f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Xunit.Record.Exception(act);
    Assert.Null(exception);
}
[Fact]
void TestDifferenceWithinToleranceDoesNotThrow()
{
    var adjacency = new float[,] { { 0f, 0f }, { 0.000001f, 0f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Xunit.Record.Exception(act);
    Assert.Null(exception);
}
[Fact]
void TestDifferenceAboveToleranceThrowsArgumentException()
{
    var adjacency = new float[,] { { 0f, 0f }, { 0.0000011f, 0f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Assert.Throws<System.ArgumentException>(act);
    Assert.Equal("Matrix must be symmetric!", exception.Message);
}
[Fact]
void TestNaNEntriesDoNotThrow()
{
    var adjacency = new float[,] { { 0f, float.NaN }, { float.NaN, 0f } };
    System.Action act = () => Method_id_328.ValidateGraph(adjacency);
    var exception = Xunit.Record.Exception(act);
    Assert.Null(exception);
}

    }
}
