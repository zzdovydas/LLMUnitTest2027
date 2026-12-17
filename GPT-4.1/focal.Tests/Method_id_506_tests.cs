using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchWithEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void SearchWithSingleElementArrayAndTargetPresentReturnsZero() { int[] arr = new int[] { 5 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void SearchWithSingleElementArrayAndTargetAbsentReturnsMinusOne() { int[] arr = new int[] { 3 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void SearchWithMultipleElementsTargetPresentFirstPositionReturnsZero() { int[] arr = new int[] { 2, 3, 4, 5 }; int target = 2; int result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] public void SearchWithMultipleElementsTargetPresentLastPositionReturnsIndex() { int[] arr = new int[] { 2, 3, 4, 5 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(3, result); }
[Fact] public void SearchWithMultipleElementsTargetPresentMiddlePositionReturnsIndex() { int[] arr = new int[] { 2, 3, 4, 5 }; int target = 4; int result = Method_id_506.Search(arr, target); Assert.Equal(2, result); }
[Fact] public void SearchWithMultipleElementsTargetAbsentReturnsMinusOne() { int[] arr = new int[] { 2, 3, 4, 5 }; int target = 8; int result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] public void SearchWithDuplicateTargetsReturnsFirstIndex() { int[] arr = new int[] { 1, 5, 3, 5, 4 }; int target = 5; int result = Method_id_506.Search(arr, target); Assert.Equal(1, result); }

    }
}
