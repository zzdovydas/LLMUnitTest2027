using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortNullArrayThrowsNullReferenceException() { Method_id_306 sorter = new Method_id_306(); int[] arr = null; Assert.Throws<NullReferenceException>(() => sorter.Sort(arr)); }
[Fact] public void TestSortEmptyArrayDoesNothing() { Method_id_306 sorter = new Method_id_306(); int[] arr = new int[] {}; sorter.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSortSingleElementArrayDoesNothing() { Method_id_306 sorter = new Method_id_306(); int[] arr = new int[] { 5 }; int[] expected = new int[] { 5 }; sorter.Sort(arr); Assert.Equal(expected, arr); }
[Fact] public void TestSortAlreadySortedArray() { Method_id_306 sorter = new Method_id_306(); int[] arr = new int[] { 1, 2, 3, 4, 5 }; int[] expected = new int[] { 1, 2, 3, 4, 5 }; sorter.Sort(arr); Assert.Equal(expected, arr); }

    }
}
