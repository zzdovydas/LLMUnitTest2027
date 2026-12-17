using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsTrue() { var obj = new Method_id_487(); int[] input = new int[0]; bool result = obj.CheckAligned(input); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var obj = new Method_id_487(); int[] input = new int[] { 5 }; bool result = obj.CheckAligned(input); Assert.True(result); }
[Fact] public void TestSortedArrayReturnsTrue() { var obj = new Method_id_487(); int[] input = new int[] { 1, 2, 3, 4, 5 }; bool result = obj.CheckAligned(input); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { var obj = new Method_id_487(); int[] input = new int[] { 1, 3, 2 }; bool result = obj.CheckAligned(input); Assert.False(result); }
[Fact] public void TestArrayWithDuplicatesReturnsTrue() { var obj = new Method_id_487(); int[] input = new int[] { 1, 1, 2, 2, 3 }; bool result = obj.CheckAligned(input); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_487(); Assert.Throws<NullReferenceException>(() => obj.CheckAligned(null)); }

    }
}
