using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayReturnsTrue() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 1, 2, 3, 4, 5 }); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 1, 3, 2, 4 }); Assert.False(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[0]); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 7 }); Assert.True(result); }
[Fact] public void TestEqualElementsArrayReturnsTrue() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 2, 2, 2, 2 }); Assert.True(result); }
[Fact] public void TestDescendingArrayReturnsFalse() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 5, 4, 3, 2, 1 }); Assert.False(result); }
[Fact] public void TestLastPairUnsortedReturnsFalse() { var obj = new Method_id_487(); var result = obj.CheckAligned(new int[] { 1, 2, 3, 2 }); Assert.False(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var obj = new Method_id_487(); Assert.Throws<NullReferenceException>(() => obj.CheckAligned(null)); }

    }
}
