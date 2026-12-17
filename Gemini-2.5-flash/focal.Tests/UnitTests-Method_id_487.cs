using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { Method_id_487 instance = new Method_id_487(); int[] array = null; Assert.Throws<NullReferenceException>(() => instance.CheckAligned(array)); }
[Fact] public void TestEmptyArrayReturnsTrue() { Method_id_487 instance = new Method_id_487(); int[] array = new int[0]; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { Method_id_487 instance = new Method_id_487(); int[] array = new int[] { 5 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestPerfectlySortedArrayReturnsTrue() { Method_id_487 instance = new Method_id_487(); int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestArrayWithDuplicatesSortedReturnsTrue() { Method_id_487 instance = new Method_id_487(); int[] array = new int[] { 1, 1, 2, 2, 3 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalseEarly() { Method_id_487 instance = new Method_id_487(); int[] array = new int[] { 5, 4, 3, 2, 1 }; bool result = instance.CheckAligned(array); Assert.False(result); }
[Fact] public void TestPartiallyUnsortedArrayReturnsFalse() { Method_id_487 instance = new Method_id_487(); int[] array = new int[] { 1, 2, 5, 4, 3 }; bool result = instance.CheckAligned(array); Assert.False(result); }

    }
}
