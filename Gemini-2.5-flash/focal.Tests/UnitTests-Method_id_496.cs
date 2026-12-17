using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedReturnsTrueForSortedArray() { Method_id_496 instance = new Method_id_496(); int[] array = {1, 2, 3, 4, 5}; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestSortedReturnsTrueForArrayWithDuplicates() { Method_id_496 instance = new Method_id_496(); int[] array = {1, 2, 2, 3, 4}; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestSortedReturnsTrueForSingleElementArray() { Method_id_496 instance = new Method_id_496(); int[] array = {5}; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestSortedReturnsTrueForEmptyArray() { Method_id_496 instance = new Method_id_496(); int[] array = {}; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestSortedReturnsFalseForUnsortedArrayAtBeginning() { Method_id_496 instance = new Method_id_496(); int[] array = {5, 1, 2, 3}; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestSortedReturnsFalseForUnsortedArrayInMiddle() { Method_id_496 instance = new Method_id_496(); int[] array = {1, 5, 2, 3}; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestSortedReturnsFalseForUnsortedArrayAtEnd() { Method_id_496 instance = new Method_id_496(); int[] array = {1, 2, 5, 3}; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestSortedThrowsNullReferenceExceptionForNullArray() { Method_id_496 instance = new Method_id_496(); int[] array = null; Assert.Throws<System.NullReferenceException>(() => instance.Sorted(array, 0)); }

    }
}
