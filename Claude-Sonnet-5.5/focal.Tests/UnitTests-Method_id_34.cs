using Xunit;

namespace focal.Tests
{
    public class Method_id_34Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSortedAndPrinted() { int[] array = new int[] { 3, 1, 2 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 3); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 1, 2, 3 }, array); Assert.Equal("1/2/3/", writer.ToString()); }
[Fact] public void TestAlreadySortedArrayWithDuplicatesBreaksEarly() { int[] array = new int[] { 1, 2, 3 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 3); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 1, 2, 3 }, array); Assert.Equal("1/2/3/", writer.ToString()); }
[Fact] public void TestReverseSortedArray() { int[] array = new int[] { 5, 4, 3, 2, 1 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 5); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); Assert.Equal("1/2/3/4/5/", writer.ToString()); }
[Fact] public void TestArrayWithEqualElements() { int[] array = new int[] { 2, 2, 2 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 3); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 2, 2, 2 }, array); Assert.Equal("2/2/2/", writer.ToString()); }
[Fact] public void TestSingleElementArray() { int[] array = new int[] { 7 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 1); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 7 }, array); Assert.Equal("7/", writer.ToString()); }
[Fact] public void TestEmptyArrayWithZeroLengthPrintsNothing() { int[] array = new int[0]; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 0); } finally { Console.SetOut(original); } Assert.Empty(array); Assert.Equal("", writer.ToString()); }
[Fact] public void TestTwoElementsUnsorted() { int[] array = new int[] { 9, 1 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 2); } finally { Console.SetOut(original); } Assert.Equal(new int[] { 1, 9 }, array); Assert.Equal("1/9/", writer.ToString()); }
[Fact] public void TestNegativeNumbersSorted() { int[] array = new int[] { 0, -5, 3, -1 }; var writer = new System.IO.StringWriter(); var original = Console.Out; Console.SetOut(writer); try { Method_id_34.BubbleSortSecond(array, 4); } finally { Console.SetOut(original); } Assert.Equal(new int[] { -5, -1, 0, 3 }, array); Assert.Equal("-5/-1/0/3/", writer.ToString()); }

    }
}
