using Xunit;

namespace focal.Tests
{
    public class Method_id_433Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindsDuplicateInMinimalValidArray() { int[] nums = new[] { 1, 1 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(1, result); }
[Fact] public void FindsDuplicateAfterMultipleCycleIterations() { int[] nums = new[] { 1, 3, 4, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] public void FindsDuplicateWhenDuplicateIsAtInitialValue() { int[] nums = new[] { 3, 1, 3, 4, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(3, result); }
[Fact] public void FindsDuplicateInLongerValidArray() { int[] nums = new[] { 2, 5, 9, 6, 9, 3, 8, 9, 7, 1 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(9, result); }
[Fact] public void FindsDuplicateWhenCycleEntryRequiresSecondPhaseIterations() { int[] nums = new[] { 1, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] public void ThrowsNullReferenceExceptionForNullArray() { int[] nums = null; System.Action act = () => Method_id_433.FindTheDuplicate(nums); Assert.Throws<System.NullReferenceException>(act); }
[Fact] public void ThrowsIndexOutOfRangeExceptionForEmptyArray() { int[] nums = new int[0]; System.Action act = () => Method_id_433.FindTheDuplicate(nums); Assert.Throws<System.IndexOutOfRangeException>(act); }

    }
}
