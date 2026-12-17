using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] nums = new int[0]; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsElement() { int[] nums = new int[] { 7 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(7, result); }
[Fact] public void TestArrayWithAllPairsReturnsZero() { int[] nums = new int[] { 1, 1, 2, 2, 3, 3 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] public void TestArrayWithOneSingleNumberReturnsThatNumber() { int[] nums = new int[] { 2, 2, 3, 4, 4 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(3, result); }
[Fact] public void TestArrayWithNegativeAndPositiveNumbers() { int[] nums = new int[] { -1, -2, -2, -1, 5 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(5, result); }
[Fact] public void TestArrayWithZeroAndPairs() { int[] nums = new int[] { 0, 0, 8 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(8, result); }

    }
}
