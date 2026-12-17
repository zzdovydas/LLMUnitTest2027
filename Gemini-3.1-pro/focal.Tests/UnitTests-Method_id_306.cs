using Xunit;

namespace focal.Tests
{
    public class Method_id_306Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrowAndRemainsEmpty() { var obj = new Method_id_306(); int[] arr = new int[0]; obj.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var obj = new Method_id_306(); int[] arr = new int[] { 1 }; obj.Sort(arr); Assert.Equal(new int[] { 1 }, arr); }
[Fact] public void TestThreeElementUnsortedArraySortsFromIndexOne() { var obj = new Method_id_306(); int[] arr = new int[] { 3, 2, 1 }; obj.Sort(arr); Assert.Equal(new int[] { 3, 1, 2 }, arr); }
[Fact] public void TestThreeElementSortedArrayRemainsUnchanged() { var obj = new Method_id_306(); int[] arr = new int[] { 1, 2, 3 }; obj.Sort(arr); Assert.Equal(new int[] { 1, 2, 3 }, arr); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_306(); int[] arr = null; Assert.Throws<NullReferenceException>(() => obj.Sort(arr)); }

    }
}
