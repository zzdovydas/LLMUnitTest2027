using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementReturnsElement() { int[] nums = new int[] { 5 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(5, result); }
[Fact] internal void TestTwoSameElementsReturnsZero() { int[] nums = new int[] { 3, 3 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] internal void TestThreeElementsWithOneSingleReturnsUnique() { int[] nums = new int[] { 2, 2, 1 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(1, result); }
[Fact] internal void TestMultipleElementsWithOneSingleReturnsUnique() { int[] nums = new int[] { 4, 1, 2, 1, 2 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(4, result); }
[Fact] internal void TestEmptyArrayReturnsZero() { int[] nums = new int[] { }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] internal void TestNegativeNumbersReturnsUnique() { int[] nums = new int[] { -1, -1, -2 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(-2, result); }
[Fact] internal void TestMixedPositiveNegativeReturnsUnique() { int[] nums = new int[] { -5, 3, -5, 3, 7 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(7, result); }
[Fact] internal void TestZeroWithOtherElementsReturnsUnique() { int[] nums = new int[] { 0, 1, 0 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(1, result); }
[Fact] internal void TestSingleZeroReturnsZero() { int[] nums = new int[] { 0 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] internal void TestLargeNumbersReturnsUnique() { int[] nums = new int[] { 2147483647, 2147483647, 100 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(100, result); }

    }
}
