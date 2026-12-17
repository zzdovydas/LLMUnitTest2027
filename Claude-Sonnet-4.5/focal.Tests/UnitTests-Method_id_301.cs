using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSearchFindsElementAtMidpoint() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(3, nums, 0, 4); Assert.Equal(2, result); }
[Fact] internal void TestSearchFindsElementInLeftHalf() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(2, nums, 0, 4); Assert.Equal(1, result); }
[Fact] internal void TestSearchFindsElementInRightHalf() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(4, nums, 0, 4); Assert.Equal(3, result); }
[Fact] internal void TestSearchElementNotFound() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(10, nums, 0, 4); Assert.Equal(-1, result); }
[Fact] internal void TestSearchLowGreaterThanHigh() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(3, nums, 4, 2); Assert.Equal(-1, result); }
[Fact] internal void TestSearchSingleElementFound() { var instance = new Method_id_301(); int[] nums = new int[] {5}; int result = instance.Search(5, nums, 0, 0); Assert.Equal(0, result); }
[Fact] internal void TestSearchSingleElementNotFound() { var instance = new Method_id_301(); int[] nums = new int[] {5}; int result = instance.Search(3, nums, 0, 0); Assert.Equal(-1, result); }
[Fact] internal void TestSearchFirstElement() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(1, nums, 0, 4); Assert.Equal(0, result); }
[Fact] internal void TestSearchLastElement() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2, 3, 4, 5}; int result = instance.Search(5, nums, 0, 4); Assert.Equal(4, result); }
[Fact] internal void TestSearchElementLessThanMid() { var instance = new Method_id_301(); int[] nums = new int[] {10, 20, 30, 40, 50}; int result = instance.Search(15, nums, 0, 4); Assert.Equal(-1, result); }
[Fact] internal void TestSearchWithNegativeNumbers() { var instance = new Method_id_301(); int[] nums = new int[] {-5, -3, -1, 0, 2}; int result = instance.Search(-1, nums, 0, 4); Assert.Equal(2, result); }
[Fact] internal void TestSearchTwoElementsFirst() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2}; int result = instance.Search(1, nums, 0, 1); Assert.Equal(0, result); }
[Fact] internal void TestSearchTwoElementsSecond() { var instance = new Method_id_301(); int[] nums = new int[] {1, 2}; int result = instance.Search(2, nums, 0, 1); Assert.Equal(1, result); }

    }
}
