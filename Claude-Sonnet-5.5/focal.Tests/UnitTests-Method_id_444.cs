using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] nums = new int[0]; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] public void TestSingleElementReturnsThatElement() { int[] nums = new int[] { 5 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(5, result); }
[Fact] public void TestPairsAndOneSingleReturnsSingle() { int[] nums = new int[] { 4, 1, 2, 1, 2 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(4, result); }
[Fact] public void TestAllPairsReturnsZero() { int[] nums = new int[] { 3, 3, 7, 7 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumbersReturnsSingleNegative() { int[] nums = new int[] { -1, 2, 2 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(-1, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_444.FindSingleNumber(null)); }
[Theory] [InlineData(new int[] { 0 }, 0)] [InlineData(new int[] { 0, 0, 9 }, 9)] [InlineData(new int[] { 10, 20, 10 }, 20)] public void TestVariousInputsReturnExpected(int[] nums, int expected) { int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, result); }

    }
}
