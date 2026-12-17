using Xunit;

namespace focal.Tests
{
    public class Method_id_494Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestReverseWholeArray()
{
    var sut = new Method_id_494();
    var array = new[] { 1, 2, 3, 4, 5 };
    var expected = new[] { 5, 4, 3, 2, 1 };

    sut.Reverse(array, 0, 4);

    Assert.Equal(expected, array);
}
[Fact]
void TestReverseSubrangePreservesElementsOutsideRange()
{
    var sut = new Method_id_494();
    var array = new[] { 10, 20, 30, 40, 50 };
    var expected = new[] { 10, 40, 30, 20, 50 };

    sut.Reverse(array, 1, 3);

    Assert.Equal(expected, array);
}
[Fact]
void TestReverseSingleElementRangeLeavesArrayUnchanged()
{
    var sut = new Method_id_494();
    var array = new[] { 7, 8, 9 };
    var expected = new[] { 7, 8, 9 };

    sut.Reverse(array, 1, 1);

    Assert.Equal(expected, array);
}
[Fact]
void TestReverseEmptyRangeLeavesArrayUnchanged()
{
    var sut = new Method_id_494();
    var array = new[] { 1, 2, 3, 4 };
    var expected = new[] { 1, 2, 3, 4 };

    sut.Reverse(array, 3, 2);

    Assert.Equal(expected, array);
}
[Fact]
void TestReverseEmptyArrayWithEmptyRangeLeavesArrayUnchanged()
{
    var sut = new Method_id_494();
    var array = new int[0];

    sut.Reverse(array, 0, -1);

    Assert.Empty(array);
}
[Fact]
void TestReverseNullArrayThrowsNullReferenceException()
{
    var sut = new Method_id_494();

    Assert.Throws<System.NullReferenceException>(() => sut.Reverse(null, 0, 0));
}
[Fact]
void TestReverseOutOfRangeEndingThrowsIndexOutOfRangeException()
{
    var sut = new Method_id_494();
    var array = new[] { 1, 2 };

    Assert.Throws<System.IndexOutOfRangeException>(() => sut.Reverse(array, 0, 2));
}

    }
}
