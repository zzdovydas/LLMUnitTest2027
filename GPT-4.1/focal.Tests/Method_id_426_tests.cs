using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void WhenArrayIsEmptyReturnsMinusOne() { int[] arr = new int[0]; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, -1); Assert.Equal(-1, result); }
[Fact] public void WhenSingleElementArrayFoundReturnsIndex() { int[] arr = new int[] { 10 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, 0); Assert.Equal(0, result); }
[Fact] public void WhenSingleElementArrayNotFoundReturnsMinusOne() { int[] arr = new int[] { 10 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 5, 0, 0); Assert.Equal(-1, result); }
[Fact] public void SearchesForElementInArrayReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 7, 0, 4); Assert.Equal(3, result); }
[Fact] public void SearchesForElementNotInArrayReturnsMinusOne() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 6, 0, 4); Assert.Equal(-1, result); }
[Fact] public void SearchesForElementAtBeginningReturnsZero() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 1, 0, 4); Assert.Equal(0, result); }
[Fact] public void SearchesForElementAtEndReturnsCorrectIndex() { int[] arr = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 9, 0, 4); Assert.Equal(4, result); }
[Fact] public void HighLowerThanLowReturnsMinusOne() { int[] arr = new int[] { 1, 2, 3 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 2, 2, 1); Assert.Equal(-1, result); }

    }
}
