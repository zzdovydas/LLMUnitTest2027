using Xunit;

namespace focal.Tests
{
    public class Method_id_393Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MergeTwoEmptyArraysReturnsEmptyArray() { int[] left = new int[] {}; int[] right = new int[] {}; int[] expected = new int[] {}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeLeftEmptyArrayReturnsRightArray() { int[] left = new int[] {}; int[] right = new int[] {1, 2, 3}; int[] expected = new int[] {1, 2, 3}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeRightEmptyArrayReturnsLeftArray() { int[] left = new int[] {1, 2, 3}; int[] right = new int[] {}; int[] expected = new int[] {1, 2, 3}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeInterleavingArraysReturnsSortedArray() { int[] left = new int[] {1, 3, 5}; int[] right = new int[] {2, 4, 6}; int[] expected = new int[] {1, 2, 3, 4, 5, 6}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeLeftElementsAllSmallerReturnsSortedArray() { int[] left = new int[] {1, 2, 3}; int[] right = new int[] {4, 5, 6}; int[] expected = new int[] {1, 2, 3, 4, 5, 6}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeRightElementsAllSmallerReturnsSortedArray() { int[] left = new int[] {4, 5, 6}; int[] right = new int[] {1, 2, 3}; int[] expected = new int[] {1, 2, 3, 4, 5, 6}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeArraysWithDuplicatesReturnsSortedArray() { int[] left = new int[] {1, 2, 2, 4}; int[] right = new int[] {2, 3, 3, 5}; int[] expected = new int[] {1, 2, 2, 2, 3, 3, 4, 5}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeArraysWithNegativeNumbersReturnsSortedArray() { int[] left = new int[] {-5, -3, 0}; int[] right = new int[] {-4, -1, 2}; int[] expected = new int[] {-5, -4, -3, -1, 0, 2}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeArraysLeftFinishesFirstReturnsSortedArray() { int[] left = new int[] {1, 2, 10}; int[] right = new int[] {3, 4, 5, 6, 7}; int[] expected = new int[] {1, 2, 3, 4, 5, 6, 7, 10}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeArraysRightFinishesFirstReturnsSortedArray() { int[] left = new int[] {3, 4, 5, 6, 7}; int[] right = new int[] {1, 2, 10}; int[] expected = new int[] {1, 2, 3, 4, 5, 6, 7, 10}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeSingleElementArraysReturnsSortedArray() { int[] left = new int[] {5}; int[] right = new int[] {1}; int[] expected = new int[] {1, 5}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }
[Fact] public void MergeSingleElementArraysOtherOrderReturnsSortedArray() { int[] left = new int[] {1}; int[] right = new int[] {5}; int[] expected = new int[] {1, 5}; int[] actual = Method_id_393.merge(left, right); Assert.Equal(expected, actual); }

    }
}
