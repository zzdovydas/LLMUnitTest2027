using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestMergesInterleavedValuesAndLeavesOutsideRangeUnchanged()
{
    var sut = new Method_id_307();
    var arr = new[] { 99, -5, 2, 2, 7, -1, 3, 100 };
    sut.Merge(arr, 1, 4, 6);
    Assert.Equal(new[] { 99, -5, -1, 2, 2, 3, 7, 100 }, arr);
}
[Fact]
void TestMergesWithRightRangeRemainder()
{
    var sut = new Method_id_307();
    var arr = new[] { 88, 1, 4, 2, 5, 6, 99 };
    sut.Merge(arr, 1, 2, 5);
    Assert.Equal(new[] { 88, 1, 2, 4, 5, 6, 99 }, arr);
}
[Fact]
void TestMergesWhenRightRangeIsEmpty()
{
    var sut = new Method_id_307();
    var arr = new[] { 8, -2, 4, 9 };
    sut.Merge(arr, 1, 2, 2);
    Assert.Equal(new[] { 8, -2, 4, 9 }, arr);
}
[Fact]
void TestMergesWhenLeftRangeIsEmpty()
{
    var sut = new Method_id_307();
    var arr = new[] { 8, -2, 4, 9 };
    sut.Merge(arr, 1, 0, 3);
    Assert.Equal(new[] { 8, -2, 4, 9 }, arr);
}
[Fact]
void TestMergesEmptyRangeWithoutChangingArray()
{
    var sut = new Method_id_307();
    var arr = new int[0];
    sut.Merge(arr, 0, -1, -1);
    Assert.Empty(arr);
}

    }
}
