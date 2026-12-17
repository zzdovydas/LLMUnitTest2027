using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SelectionSortEmptyArrayReturnsEmptyArray() { var method = new Method_id_23(); var input = new int[0]; var result = method.SelectionSort(input); Assert.Equal(new int[0], result); }
[Fact] public void SelectionSortSingleElementArrayReturnsSameArray() { var method = new Method_id_23(); var input = new int[] {5}; var result = method.SelectionSort(input); Assert.Equal(new int[] {5}, result); }
[Fact] public void SelectionSortAlreadySortedArrayReturnsSameOrder() { var method = new Method_id_23(); var input = new int[] {1,2,3,4,5}; var result = method.SelectionSort(input); Assert.Equal(new int[] {1,2,3,4,5}, result); }
[Fact] public void SelectionSortReverseSortedArrayReturnsSortedArray() { var method = new Method_id_23(); var input = new int[] {5,4,3,2,1}; var result = method.SelectionSort(input); Assert.Equal(new int[] {1,2,3,4,5}, result); }
[Fact] public void SelectionSortUnsortedArrayReturnsSortedArray() { var method = new Method_id_23(); var input = new int[] {3,1,4,5,2}; var result = method.SelectionSort(input); Assert.Equal(new int[] {1,2,3,4,5}, result); }
[Fact] public void SelectionSortArrayWithDuplicatesSortsCorrectly() { var method = new Method_id_23(); var input = new int[] {2,3,2,1,3}; var result = method.SelectionSort(input); Assert.Equal(new int[] {1,2,2,3,3}, result); }
[Fact] public void SelectionSortArrayWithNegativeNumbersSortsCorrectly() { var method = new Method_id_23(); var input = new int[] {-2,-1,0,1,2}; var result = method.SelectionSort(input); Assert.Equal(new int[] {-2,-1,0,1,2}, result); }
[Fact] public void SelectionSortArrayWithAllIdenticalElementsReturnsSameArray() { var method = new Method_id_23(); var input = new int[] {7,7,7,7}; var result = method.SelectionSort(input); Assert.Equal(new int[] {7,7,7,7}, result); }

    }
}
