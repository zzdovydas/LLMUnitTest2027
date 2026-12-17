using Xunit;

namespace focal.Tests
{
    public class Method_id_34Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAlreadySortedArrayPrintsCorrectOrder() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {1,2,3,4}; Method_id_34.BubbleSortSecond(array, 4); string expected = "1/2/3/4/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestReverseSortedArraySortsCorrectly() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {4,3,2,1}; Method_id_34.BubbleSortSecond(array, 4); string expected = "1/2/3/4/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestArrayWithDuplicatesSortsCorrectly() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {3,1,2,1}; Method_id_34.BubbleSortSecond(array, 4); string expected = "1/1/2/3/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestAllElementsEqualSortsCorrectly() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {1,1,1,1}; Method_id_34.BubbleSortSecond(array, 4); string expected = "1/1/1/1/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestSingleElementArrayPrintsSingleElement() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {7}; Method_id_34.BubbleSortSecond(array, 1); string expected = "7/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestTwoElementArrayNoSwapNeeded() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {1,2}; Method_id_34.BubbleSortSecond(array, 2); string expected = "1/2/"; Assert.Contains(expected, sw.ToString()); }
[Fact] public void TestTwoElementArraySwapNeeded() { var sw = new System.IO.StringWriter(); Console.SetOut(sw); int[] array = new int[] {2,1}; Method_id_34.BubbleSortSecond(array, 2); string expected = "1/2/"; Assert.Contains(expected, sw.ToString()); }

    }
}
