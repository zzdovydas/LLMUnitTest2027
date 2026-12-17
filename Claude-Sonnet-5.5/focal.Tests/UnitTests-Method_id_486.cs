using Xunit;

namespace focal.Tests
{
    public class Method_id_486Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFirstSmallerThanSecondAndThirdReturnsFirst() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 1, 2, 3 }); Assert.Equal(1, result); }
[Fact] public void TestSecondSmallerThanFirstAndThirdReturnsSecond() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 5, 2, 3 }); Assert.Equal(2, result); }
[Fact] public void TestThirdSmallestAfterFirstSmallerThanSecondReturnsThird() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 3, 4, 1 }); Assert.Equal(1, result); }
[Fact] public void TestThirdSmallestAfterSecondSmallerThanFirstReturnsThird() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 5, 4, 1 }); Assert.Equal(1, result); }
[Fact] public void TestEqualFirstAndSecondUsesSecondBranch() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 2, 2, 3 }); Assert.Equal(2, result); }
[Fact] public void TestAllEqualReturnsSameValue() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { 4, 4, 4 }); Assert.Equal(4, result); }
[Fact] public void TestNonZeroStartIndexReturnsSmallestOfWindow() { var instance = new Method_id_486(); int result = instance.SmallestNumber(2, new int[] { 0, 0, 7, 3, 5 }); Assert.Equal(3, result); }
[Fact] public void TestNegativeNumbersReturnsSmallest() { var instance = new Method_id_486(); int result = instance.SmallestNumber(0, new int[] { -1, -5, -3 }); Assert.Equal(-5, result); }
[Fact] public void TestStartIndexOutOfRangeThrowsIndexOutOfRangeException() { var instance = new Method_id_486(); Assert.Throws<IndexOutOfRangeException>(() => instance.SmallestNumber(1, new int[] { 1, 2, 3 })); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_486(); Assert.Throws<NullReferenceException>(() => instance.SmallestNumber(0, null)); }

    }
}
