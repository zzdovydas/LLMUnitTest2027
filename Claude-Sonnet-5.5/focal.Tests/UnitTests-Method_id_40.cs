using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 5, 3, 1, 4, 2 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestAlreadySortedArrayRemainsSame() { int[] input = new int[] { 1, 2, 3, 4 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { 1, 2, 3, 4 }, input); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] input = new int[] { 9, 7, 5, 3, 1 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, input); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] input = new int[] { 3, 1, 3, 2, 1 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, input); }
[Fact] public void TestEmptyArrayDoesNotThrow() { int[] input = new int[0]; Method_id_40.InsertionSort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] input = new int[] { 42 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { 42 }, input); }
[Fact] public void TestNegativeNumbersAreSorted() { int[] input = new int[] { 0, -5, 3, -1, 2 }; Method_id_40.InsertionSort(input); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_40.InsertionSort(null)); }
[Fact] public void TestConsoleOutputContainsHeaders() { int[] input = new int[] { 2, 1 }; StringWriter writer = new StringWriter(); TextWriter original = Console.Out; Console.SetOut(writer); try { Method_id_40.InsertionSort(input); } finally { Console.SetOut(original); } string output = writer.ToString(); Assert.Contains("This is the insertion sort:", output); Assert.Contains("From: ", output); Assert.Contains("To: ", output); Assert.Contains("2 1 ", output); Assert.Contains("1 2 ", output); }

    }
}
