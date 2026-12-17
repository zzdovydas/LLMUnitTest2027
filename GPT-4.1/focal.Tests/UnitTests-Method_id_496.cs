using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayReturnsTrue() { var obj = new Method_id_496(); int[] input = { 1, 2, 3, 4 }; bool result = obj.Sorted(input, 0); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { var obj = new Method_id_496(); int[] input = { 1, 3, 2, 4 }; bool result = obj.Sorted(input, 0); Assert.False(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var obj = new Method_id_496(); int[] input = new int[0]; bool result = obj.Sorted(input, 0); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var obj = new Method_id_496(); int[] input = { 42 }; bool result = obj.Sorted(input, 0); Assert.True(result); }
[Fact] public void TestArrayWithEqualElementsReturnsTrue() { var obj = new Method_id_496(); int[] input = { 2, 2, 2, 2 }; bool result = obj.Sorted(input, 0); Assert.True(result); }
[Fact] public void TestArrayWithDecreasingOrderReturnsFalse() { var obj = new Method_id_496(); int[] input = { 5, 4, 3, 2, 1 }; bool result = obj.Sorted(input, 0); Assert.False(result); }

    }
}
