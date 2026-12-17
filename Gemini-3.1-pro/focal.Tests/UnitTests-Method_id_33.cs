using Xunit;

namespace focal.Tests
{
    public class Method_id_33Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BubbleSortFirstSortsAndPrintsCorrectly() { var array = new int[] { 3, 2, 2, 1 }; var n = 4; var expected = new int[] { 1, 2, 2, 3 }; var sw = new System.IO.StringWriter(); var originalOut = System.Console.Out; try { System.Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal("your answer is:1/2/2/3/", sw.ToString()); } finally { System.Console.SetOut(originalOut); } Assert.Equal(expected, array); }
[Fact] public void BubbleSortFirstZeroElementsPrintsOnlyPrefix() { var array = new int[] { 1, 2 }; var n = 0; var sw = new System.IO.StringWriter(); var originalOut = System.Console.Out; try { System.Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal("your answer is:", sw.ToString()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortFirstAlreadySortedDoesNotSwap() { var array = new int[] { 1, 2, 3 }; var n = 3; var expected = new int[] { 1, 2, 3 }; var sw = new System.IO.StringWriter(); var originalOut = System.Console.Out; try { System.Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal("your answer is:1/2/3/", sw.ToString()); } finally { System.Console.SetOut(originalOut); } Assert.Equal(expected, array); }
[Fact] public void BubbleSortFirstNegativeNPrintsOnlyPrefix() { var array = new int[] { 5, 4, 3 }; var n = -1; var sw = new System.IO.StringWriter(); var originalOut = System.Console.Out; try { System.Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal("your answer is:", sw.ToString()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void BubbleSortFirstNullArrayThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_33.BubbleSortFirst(null, 2)); }

    }
}
