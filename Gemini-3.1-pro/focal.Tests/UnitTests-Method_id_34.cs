using Xunit;

namespace focal.Tests
{
    public class Method_id_34Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BubbleSortSecondSortsUnsortedArray() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[] { 3, 1, 4, 2 }; Method_id_34.BubbleSortSecond(array, 4); var result = sw.ToString(); Assert.Equal("1/2/3/4/", result); Assert.Equal(new int[] { 1, 2, 3, 4 }, array); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortSecondHandlesSortedArray() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[] { 1, 2, 3, 4 }; Method_id_34.BubbleSortSecond(array, 4); var result = sw.ToString(); Assert.Equal("1/2/3/4/", result); Assert.Equal(new int[] { 1, 2, 3, 4 }, array); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortSecondHandlesReverseSortedArray() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[] { 5, 4, 3, 2, 1 }; Method_id_34.BubbleSortSecond(array, 5); var result = sw.ToString(); Assert.Equal("1/2/3/4/5/", result); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, array); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortSecondHandlesZeroElements() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[0]; Method_id_34.BubbleSortSecond(array, 0); var result = sw.ToString(); Assert.Equal("", result); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortSecondHandlesSingleElement() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[] { 42 }; Method_id_34.BubbleSortSecond(array, 1); var result = sw.ToString(); Assert.Equal("42/", result); Assert.Equal(new int[] { 42 }, array); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortSecondHandlesDuplicates() { var originalOut = System.Console.Out; try { var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); int[] array = new int[] { 3, 3, -2, -2 }; Method_id_34.BubbleSortSecond(array, 4); var result = sw.ToString(); Assert.Equal("-2/-2/3/3/", result); Assert.Equal(new int[] { -2, -2, 3, 3 }, array); } finally { System.Console.SetOut(originalOut); } }

    }
}
