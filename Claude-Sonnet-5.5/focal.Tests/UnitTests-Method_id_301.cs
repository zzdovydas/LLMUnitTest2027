using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { var obj = new Method_id_301(); int[] nums = new int[0]; int result = obj.Search(5, nums, 0, -1); Assert.Equal(-1, result); }
[Fact] public void TestItemFoundAtMidReturnsMidIndex() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 3, 5, 7, 9 }; int result = obj.Search(5, nums, 0, 4); Assert.Equal(2, result); }
[Fact] public void TestTargetLessThanMidFoundInLeftHalf() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 3, 5, 7, 9 }; int result = obj.Search(1, nums, 0, 4); Assert.Equal(0, result); }
[Fact] public void TestTargetLessThanAllElementsReturnsMinusOne() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 3, 5 }; int result = obj.Search(0, nums, 0, 2); Assert.Equal(-1, result); }
[Fact] public void TestTargetGreaterThanMidRecursesWithLowerLow() { var obj = new Method_id_301(); int[] nums = new int[] { 5, 3 }; int result = obj.Search(5, nums, 1, 1); Assert.Equal(0, result); }

    }
}
