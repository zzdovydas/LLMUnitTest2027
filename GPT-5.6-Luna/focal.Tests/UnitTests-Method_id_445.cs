using Xunit;

namespace focal.Tests
{
    public class Method_id_445Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestTargetAtInitialMidpointReturnsTrue()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5, 7, 9 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 5);

    Assert.True(result);
}
[Fact]
void TestTargetBelowAllValuesReturnsFalse()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5, 7, 9 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 0);

    Assert.False(result);
}
[Fact]
void TestTargetAboveAllValuesReturnsFalse()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5, 7, 9 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 10);

    Assert.False(result);
}
[Fact]
void TestTargetAtFirstElementReturnsTrue()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5, 7, 9 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 1);

    Assert.True(result);
}
[Fact]
void TestTargetAtLastElementReturnsTrue()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5, 7, 9 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 9);

    Assert.True(result);
}
[Fact]
void TestTargetInLaterRowReturnsTrue()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5 },
        new[] { 7, 9, 11 },
        new[] { 13, 15, 17 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 15);

    Assert.True(result);
}
[Fact]
void TestTargetMissingBetweenValuesReturnsFalse()
{
    int[][] matrix = new[]
    {
        new[] { 1, 3, 5 },
        new[] { 7, 9, 11 },
        new[] { 13, 15, 17 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 10);

    Assert.False(result);
}
[Fact]
void TestSingleElementMatrixReturnsFalseWhenTargetIsAbsent()
{
    int[][] matrix = new[]
    {
        new[] { 42 }
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 41);

    Assert.False(result);
}
[Fact]
void TestMatrixWithEmptyFirstRowReturnsFalse()
{
    int[][] matrix = new[]
    {
        new int[0]
    };

    bool result = Method_id_445.SearchJaggedMatrix(matrix, 1);

    Assert.False(result);
}
[Fact]
void TestNullMatrixThrowsNullReferenceException()
{
    int[][] matrix = null;

    Assert.Throws<System.NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(matrix, 1));
}
[Fact]
void TestEmptyMatrixThrowsIndexOutOfRangeException()
{
    int[][] matrix = new int[0][];

    Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_445.SearchJaggedMatrix(matrix, 1));
}
[Fact]
void TestNullFirstRowThrowsNullReferenceException()
{
    int[][] matrix = new int[][]
    {
        null
    };

    Assert.Throws<System.NullReferenceException>(() => Method_id_445.SearchJaggedMatrix(matrix, 1));
}

    }
}
