using Xunit;

namespace focal.Tests
{
    public class Method_id_17Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { int[] myArray = new int[0]; int[] expected = new int[0]; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { int[] myArray = new int[] { 5 }; int[] expected = new int[] { 5 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestAlreadySortedArrayReturnsSameArray() { int[] myArray = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { int[] myArray = new int[] { 5, 4, 3, 2, 1 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestUnsortedArraySortsCorrectly() { int[] myArray = new int[] { 3, 1, 4, 1, 5, 9, 2, 6 }; int[] expected = new int[] { 1, 1, 2, 3, 4, 5, 6, 9 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { int[] myArray = new int[] { 5, 1, 3, 5, 2, 1 }; int[] expected = new int[] { 1, 1, 2, 3, 5, 5 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithNegativeNumbersSortsCorrectly() { int[] myArray = new int[] { -3, -1, -5, -2, -4 }; int[] expected = new int[] { -5, -4, -3, -2, -1 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithMixedNumbersSortsCorrectly() { int[] myArray = new int[] { 0, -5, 10, -2, 7 }; int[] expected = new int[] { -5, -2, 0, 7, 10 }; int[] actual = Method_id_17.BubbleSortMax(myArray); Assert.Equal(expected, actual); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] myArray = null; Assert.Throws<NullReferenceException>(() => Method_id_17.BubbleSortMax(myArray)); }

    }
}
