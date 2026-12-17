using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchReturnsCorrectIndexWhenElementIsFound() { var instance = new Method_id_301(); int[] nums = {1, 2, 3, 4, 5}; int result = instance.Search(3, nums, 0, 4); Assert.Equal(2, result); }
[Fact] public void SearchReturnsMinusOneWhenElementIsNotFound() { var instance = new Method_id_301(); int[] nums = {1, 2, 4, 5}; int result = instance.Search(3, nums, 0, 3); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneWhenLowIsGreaterThanHeigh() { var instance = new Method_id_301(); int[] nums = {1, 2, 3}; int result = instance.Search(1, nums, 3, 2); Assert.Equal(-1, result); }
[Fact] public void SearchFindsElementAtBeginning() { var instance = new Method_id_301(); int[] nums = {1, 2, 3, 4, 5}; int result = instance.Search(1, nums, 0, 4); Assert.Equal(0, result); }
[Fact] public void SearchFindsElementAtEnd() { var instance = new Method_id_301(); int[] nums = {1, 2, 3, 4, 5}; int result = instance.Search(5, nums, 0, 4); Assert.Equal(4, result); }
[Fact] public void SearchFindsElementWhenLowEqualsHeigh() { var instance = new Method_id_301(); int[] nums = {1, 2, 3}; int result = instance.Search(2, nums, 1, 1); Assert.Equal(1, result); }
[Fact] public void SearchReturnsMinusOneForEmptyArray() { var instance = new Method_id_301(); int[] nums = new int[0]; int result = instance.Search(1, nums, 0, -1); Assert.Equal(-1, result); }

    }
}
