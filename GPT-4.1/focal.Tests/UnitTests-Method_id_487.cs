using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[0]; var result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 5 }; var result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestSortedArrayReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2, 3, 4 }; var result = instance.CheckAligned(array); Assert.True(result); }
[Fact] public void TestDescendingArrayReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 4, 3, 2, 1 }; var result = instance.CheckAligned(array); Assert.False(result); }
[Fact] public void TestArrayWithOneUnsortedPairReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 1, 3, 2, 4 }; var result = instance.CheckAligned(array); Assert.False(result); }
[Fact] public void TestArrayWithEqualConsecutiveElementsReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 2, 2, 2, 2 }; var result = instance.CheckAligned(array); Assert.True(result); }

    }
}
