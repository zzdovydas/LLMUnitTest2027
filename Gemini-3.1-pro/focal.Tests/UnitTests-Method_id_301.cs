using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchLowGreaterThanHeighReturnsMinusOne() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 2, 3 }; int result = obj.Search(5, nums, 2, 1); Assert.Equal(-1, result); }
[Fact] public void SearchTargetEqualsItemReturnsMid() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 2, 3 }; int result = obj.Search(2, nums, 0, 2); Assert.Equal(1, result); }
[Fact] public void SearchTargetLessThanItemReturnsCorrectIndex() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 2, 3 }; int result = obj.Search(1, nums, 0, 2); Assert.Equal(0, result); }
[Fact] public void SearchTargetGreaterThanItemReturnsCorrectIndex() { var obj = new Method_id_301(); int[] nums = new int[] { 0, 5, 1 }; int result = obj.Search(5, nums, 2, 2); Assert.Equal(1, result); }
[Fact] public void SearchTargetLessThanItemMissingReturnsMinusOne() { var obj = new Method_id_301(); int[] nums = new int[] { 1, 2, 3 }; int result = obj.Search(0, nums, 0, 2); Assert.Equal(-1, result); }

    }
}
