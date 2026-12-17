using Xunit;

namespace focal.Tests
{
    public class Method_id_33Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSortedAscending() { int[] array = new int[] { 5, 3, 4, 1, 2 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { int[] array = new int[] { 1, 2, 3, 4 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { 1, 2, 3, 4 }, array); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] array = new int[] { 9, 7, 5, 3, 1 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, array); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] array = new int[] { 3, 1, 3, 2, 1 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, array); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] array = new int[] { 42 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { 42 }, array); }
[Fact] public void TestZeroLengthDoesNotModifyArray() { int[] array = new int[] { 3, 2, 1 }; Method_id_33.BubbleSortFirst(array, 0); Assert.Equal(new int[] { 3, 2, 1 }, array); }
[Fact] public void TestEmptyArrayDoesNotThrow() { int[] array = new int[0]; Method_id_33.BubbleSortFirst(array, 0); Assert.Empty(array); }
[Fact] public void TestNegativeNumbersAreSorted() { int[] array = new int[] { -1, -5, 0, 3, -2 }; Method_id_33.BubbleSortFirst(array, array.Length); Assert.Equal(new int[] { -5, -2, -1, 0, 3 }, array); }
[Fact] public void TestOutputContainsAnswerText() { int[] array = new int[] { 2, 1 }; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_33.BubbleSortFirst(array, array.Length); } finally { Console.SetOut(originalOut); } Assert.Equal("your answer is:1/2/", writer.ToString()); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_33.BubbleSortFirst(null, 3)); }

    }
}
