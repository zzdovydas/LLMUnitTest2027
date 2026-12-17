using Xunit;

namespace focal.Tests
{
    public class Method_id_433Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSimpleDuplicateReturnsCorrectValue() { int[] nums = new int[] {1, 3, 4, 2, 2}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] internal void TestDuplicateAtStartReturnsCorrectValue() { int[] nums = new int[] {2, 2, 2, 2, 2}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] internal void TestDuplicateInMiddleReturnsCorrectValue() { int[] nums = new int[] {3, 1, 3, 4, 2}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(3, result); }
[Fact] internal void TestLargerArrayWithDuplicateReturnsCorrectValue() { int[] nums = new int[] {1, 2, 3, 4, 5, 6, 7, 8, 9, 5}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(5, result); }
[Fact] internal void TestTwoElementsWithDuplicateReturnsCorrectValue() { int[] nums = new int[] {1, 1}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(1, result); }
[Fact] internal void TestThreeElementsWithDuplicateReturnsCorrectValue() { int[] nums = new int[] {2, 1, 1}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(1, result); }
[Fact] internal void TestCyclicPatternReturnsCorrectValue() { int[] nums = new int[] {1, 4, 4, 2, 3}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(4, result); }
[Fact] internal void TestLongCycleReturnsCorrectValue() { int[] nums = new int[] {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 6}; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(6, result); }

    }
}
