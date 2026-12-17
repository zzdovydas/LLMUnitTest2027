using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsTrue() { var instance = new Method_id_496(); var array = Array.Empty<int>(); var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] void TestSingleElementArrayReturnsTrue() { var instance = new Method_id_496(); var array = new[] { 42 }; var result = instance.Sorted(array, 123); Assert.True(result); }
[Fact] void TestSortedArrayReturnsTrue() { var instance = new Method_id_496(); var array = new[] { 1, 2, 2, 5, 9 }; var result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] void TestUnsortedArrayReturnsFalse() { var instance = new Method_id_496(); var array = new[] { 1, 4, 3, 5 }; var result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] void TestUnsortedArrayReturnsFalseWhenDescendingPairIsAtEnd() { var instance = new Method_id_496(); var array = new[] { 1, 2, 5, 4 }; var result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_496(); int[] array = null; Assert.Throws<NullReferenceException>(() => instance.Sorted(array, 0)); }

    }
}
