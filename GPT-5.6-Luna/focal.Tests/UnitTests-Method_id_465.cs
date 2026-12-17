using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullArrayThrowsNullReferenceException()
{
    var array = (int[])null;
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_465.Find(array, 1));
    Assert.NotNull(exception);
}
[Fact]
void TestEmptyArrayReturnsMinusOne()
{
    var array = new int[0];
    var result = Method_id_465.Find(array, 42);
    Assert.Equal(-1, result);
}
[Fact]
void TestMiddleElementReturnsItsIndex()
{
    var array = new[] { 1, 3, 5 };
    var result = Method_id_465.Find(array, 3);
    Assert.Equal(1, result);
}
[Fact]
void TestFirstElementReturnsZero()
{
    var array = new[] { 1, 3, 5 };
    var result = Method_id_465.Find(array, 1);
    Assert.Equal(0, result);
}
[Fact]
void TestLastElementReturnsLastIndex()
{
    var array = new[] { 1, 3, 5 };
    var result = Method_id_465.Find(array, 5);
    Assert.Equal(2, result);
}
[Fact]
void TestTargetLessThanAllElementsReturnsMinusOne()
{
    var array = new[] { 1, 3, 5 };
    var result = Method_id_465.Find(array, 0);
    Assert.Equal(-1, result);
}
[Fact]
void TestTargetGreaterThanAllElementsReturnsMinusOne()
{
    var array = new[] { 1, 3, 5 };
    var result = Method_id_465.Find(array, 6);
    Assert.Equal(-1, result);
}
[Fact]
void TestSingleElementFoundReturnsZero()
{
    var array = new[] { 7 };
    var result = Method_id_465.Find(array, 7);
    Assert.Equal(0, result);
}
[Fact]
void TestSingleElementLowerTargetReturnsMinusOne()
{
    var array = new[] { 7 };
    var result = Method_id_465.Find(array, 6);
    Assert.Equal(-1, result);
}
[Fact]
void TestSingleElementHigherTargetReturnsMinusOne()
{
    var array = new[] { 7 };
    var result = Method_id_465.Find(array, 8);
    Assert.Equal(-1, result);
}
[Fact]
void TestSearchMovesThroughBothHalvesReturnsMinusOne()
{
    var array = new[] { 1, 3, 5, 7, 9, 11, 13 };
    var result = Method_id_465.Find(array, 6);
    Assert.Equal(-1, result);
}
[Fact]
void TestBoundaryValuesAreFound()
{
    var array = new[] { int.MinValue, -1, 0, int.MaxValue };
    var minimumResult = Method_id_465.Find(array, int.MinValue);
    var maximumResult = Method_id_465.Find(array, int.MaxValue);
    Assert.Equal(0, minimumResult);
    Assert.Equal(3, maximumResult);
}

    }
}
