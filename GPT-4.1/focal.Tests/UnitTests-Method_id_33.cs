using Xunit;

namespace focal.Tests
{
    public class Method_id_33Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayRemainsUnchanged() { var array = new int[] {1, 2, 3, 4, 5}; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {1,2,3,4,5}, array); string expectedOutput = "your answer is:1/2/3/4/5/"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }
[Fact] public void TestArrayWithDescendingOrderIsSorted() { var array = new int[] {5, 4, 3, 2, 1}; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {1,2,3,4,5}, array); string expectedOutput = "your answer is:1/2/3/4/5/"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var array = new int[] {3, 1, 2, 3, 2}; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {1,2,2,3,3}, array); string expectedOutput = "your answer is:1/2/2/3/3/"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var array = new int[] {42}; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {42}, array); string expectedOutput = "your answer is:42/"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }
[Fact] public void TestEmptyArrayNoWrites() { var array = new int[0]; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {}, array); string expectedOutput = "your answer is:"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { var array = new int[] {-1, -3, 2, 0}; int n = array.Length; using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_33.BubbleSortFirst(array, n); Assert.Equal(new int[] {-3, -1, 0, 2}, array); string expectedOutput = "your answer is:-3/-1/0/2/"; Assert.Contains(expectedOutput, sw.ToString().Replace("\r","").Replace("\n","").Trim()); } }

    }
}
