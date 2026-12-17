using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { int[] arr = new int[] { 5, 3, 8, 1, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new int[] { 9, 7, 5, 3, 1 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, arr); }
[Fact] public void TestEmptyArrayDoesNothing() { int[] arr = new int[0]; Method_id_8.Selection_Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new int[] { 42 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 42 }, arr); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { int[] arr = new int[] { 4, 2, 4, 1, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { 1, 2, 2, 4, 4 }, arr); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { int[] arr = new int[] { 0, -5, 3, -1, 2 }; Method_id_8.Selection_Sort(arr); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_8.Selection_Sort(null)); }
[Fact] public void TestOutputIsWrittenToConsole() { int[] arr = new int[] { 3, 1, 2 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_8.Selection_Sort(arr); } finally { Console.SetOut(original); } Assert.Equal("  1  2  3", writer.ToString()); }

    }
}
