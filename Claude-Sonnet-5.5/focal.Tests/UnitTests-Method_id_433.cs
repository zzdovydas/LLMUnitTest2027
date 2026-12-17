using Xunit;

namespace focal.Tests
{
    public class Method_id_433Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDuplicateInMiddleReturnsTwo() { int[] nums = new int[] { 1, 3, 4, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] public void TestDuplicateEqualsFirstElementReturnsThree() { int[] nums = new int[] { 3, 1, 3, 4, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(3, result); }
[Fact] public void TestTwoElementsReturnsOne() { int[] nums = new int[] { 1, 1 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(1, result); }
[Fact] public void TestAllSameElementsReturnsTwo() { int[] nums = new int[] { 2, 2, 2, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] public void TestLongCycleReturnsNine() { int[] nums = new int[] { 2, 5, 9, 6, 9, 3, 8, 9, 7, 1 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(9, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] nums = null; Assert.Throws<NullReferenceException>(() => Method_id_433.FindTheDuplicate(nums)); }
[Fact] public void TestEmptyArrayThrowsIndexOutOfRangeException() { int[] nums = new int[0]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_433.FindTheDuplicate(nums)); }

    }
}
