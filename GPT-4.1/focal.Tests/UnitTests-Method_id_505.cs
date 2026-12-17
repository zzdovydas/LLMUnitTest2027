using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchReturnsIndexWhenTargetFound() { int[] arr = {1, 3, 5, 7, 9}; int target = 7; int result = Method_id_505.Search(arr, target); Assert.Equal(3, result); }
[Fact] public void SearchReturnsMinusOneWhenTargetNotFound() { int[] arr = {2, 4, 6, 8, 10}; int target = 5; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneForEmptyArray() { int[] arr = new int[0]; int target = 1; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsIndexWhenTargetIsFirstElement() { int[] arr = {10, 20, 30, 40}; int target = 10; int result = Method_id_505.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void SearchReturnsIndexWhenTargetIsLastElement() { int[] arr = {5, 15, 25, 35}; int target = 35; int result = Method_id_505.Search(arr, target); Assert.Equal(3, result); }
[Fact] public void SearchReturnsCorrectIndexForSingleElementArrayWhenFound() { int[] arr = {42}; int target = 42; int result = Method_id_505.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void SearchReturnsMinusOneForSingleElementArrayWhenNotFound() { int[] arr = {99}; int target = 50; int result = Method_id_505.Search(arr, target); Assert.Equal(-1, result); }

    }
}
