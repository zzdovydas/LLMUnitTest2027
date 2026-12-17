using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchReturnsMinusOneWhenRangeIsInvalid() { var searcher = new Method_id_301(); var nums = new[] { 1, 2, 3 }; var result = searcher.Search(2, nums, 2, 1); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMatchingMiddleIndex() { var searcher = new Method_id_301(); var nums = new[] { 1, 3, 5 }; var result = searcher.Search(3, nums, 0, nums.Length - 1); Assert.Equal(1, result); }
[Fact] public void SearchReturnsMinusOneWhenValueIsSmallerThanAllItems() { var searcher = new Method_id_301(); var nums = new[] { 1, 3, 5 }; var result = searcher.Search(0, nums, 0, nums.Length - 1); Assert.Equal(-1, result); }
[Fact] public void SearchFindsValueAfterTakingGreaterThanBranch() { var searcher = new Method_id_301(); var nums = new[] { 1, 2, 3, 4, 5, 6 }; var result = searcher.Search(4, nums, 0, nums.Length - 1); Assert.Equal(3, result); }
[Fact] public void SearchFindsFirstItemAfterTakingLessThanBranch() { var searcher = new Method_id_301(); var nums = new[] { 1, 3, 5 }; var result = searcher.Search(1, nums, 0, nums.Length - 1); Assert.Equal(0, result); }
[Fact] public void SearchReturnsMinusOneForEmptyRange() { var searcher = new Method_id_301(); var nums = new int[0]; var result = searcher.Search(10, nums, 0, -1); Assert.Equal(-1, result); }

    }
}
