using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayReturnsTrue() { var instance = new Method_id_496(); var array = new int[] { 1, 2, 3, 4, 5 }; var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { var instance = new Method_id_496(); var array = new int[] { 1, 3, 2, 4, 5 }; var result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var instance = new Method_id_496(); var array = new int[0]; var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var instance = new Method_id_496(); var array = new int[] { 7 }; var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestArrayWithEqualElementsReturnsTrue() { var instance = new Method_id_496(); var array = new int[] { 2, 2, 2, 2 }; var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestDescendingArrayReturnsFalse() { var instance = new Method_id_496(); var array = new int[] { 5, 4, 3, 2, 1 }; var result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_496(); Assert.Throws<NullReferenceException>(() => instance.Sorted(null, 0)); }

    }
}
