using Xunit;

namespace focal.Tests
{
    public class Method_id_396Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestSingleRotationReversesEachRow()
{
    var data = new System.Collections.Generic.List<int> { 1, 2, 3, 4, 5, 6 };
    var expected = new System.Collections.Generic.List<int> { 3, 2, 1, 6, 5, 4 };

    var actual = Method_id_396.LeftRotateMatrix(2, 3, 1, data);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestMultipleRotationsReturnExpectedResult()
{
    var data = new System.Collections.Generic.List<int> { 1, 2, 3, 4, 5, 6 };
    var expected = new System.Collections.Generic.List<int> { 1, 2, 3, 4, 5, 6 };

    var actual = Method_id_396.LeftRotateMatrix(2, 3, 2, data);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestEmptyDataReturnsEmptyResult()
{
    var data = new System.Collections.Generic.List<int>();

    var actual = Method_id_396.LeftRotateMatrix(0, 3, 1, data);

    Xunit.Assert.Empty(actual);
}
[Fact]
void TestEmptyDataWithRecursionReturnsEmptyResult()
{
    var data = new System.Collections.Generic.List<int>();

    var actual = Method_id_396.LeftRotateMatrix(0, 3, 2, data);

    Xunit.Assert.Empty(actual);
}
[Fact]
void TestSingleElementMatrixReturnsSameElement()
{
    var data = new System.Collections.Generic.List<int> { 42 };

    var actual = Method_id_396.LeftRotateMatrix(1, 1, 1, data);

    Xunit.Assert.Equal(new System.Collections.Generic.List<int> { 42 }, actual);
}
[Fact]
void TestDuplicateValuesAreProcessedCorrectly()
{
    var data = new System.Collections.Generic.List<int> { 1, 1, 2, 2 };
    var expected = new System.Collections.Generic.List<int> { 1, 1, 2, 2 };

    var actual = Method_id_396.LeftRotateMatrix(2, 2, 1, data);

    Xunit.Assert.Equal(expected, actual);
}
[Fact]
void TestNullDataThrowsNullReferenceException()
{
    System.Action action = () => Method_id_396.LeftRotateMatrix(1, 1, 1, null);

    Xunit.Assert.Throws<System.NullReferenceException>(action);
}
[Fact]
void TestInsufficientDataForRowThrowsArgumentOutOfRangeException()
{
    var data = new System.Collections.Generic.List<int> { 7 };
    System.Action action = () => Method_id_396.LeftRotateMatrix(1, 2, 1, data);

    Xunit.Assert.Throws<System.ArgumentOutOfRangeException>(action);
}

    }
}
