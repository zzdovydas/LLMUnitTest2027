using Xunit;

namespace focal.Tests
{
    public class Method_id_433Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDuplicateAtEndReturnsDuplicate() { int[] nums = new int[] { 1, 3, 4, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }
[Fact] public void TestDuplicateInMiddleReturnsDuplicate() { int[] nums = new int[] { 3, 1, 3, 4, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(3, result); }
[Fact] public void TestMinimalArrayReturnsDuplicate() { int[] nums = new int[] { 1, 1 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(1, result); }
[Fact] public void TestAllDuplicatesReturnsDuplicate() { int[] nums = new int[] { 2, 2, 2, 2, 2 }; int result = Method_id_433.FindTheDuplicate(nums); Assert.Equal(2, result); }

    }
}
