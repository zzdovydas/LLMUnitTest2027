using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortedArrayReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { var instance = new Method_id_496(); int[] array = new int[] { 1, 3, 2, 4, 5 }; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestArrayWithFirstElementGreaterReturnsFalse() { var instance = new Method_id_496(); int[] array = new int[] { 5, 1, 2, 3, 4 }; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestArrayWithLastPairUnsortedReturnsFalse() { var instance = new Method_id_496(); int[] array = new int[] { 1, 2, 3, 5, 4 }; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { 1 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestTwoElementSortedArrayReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { 1, 2 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestTwoElementUnsortedArrayReturnsFalse() { var instance = new Method_id_496(); int[] array = new int[] { 2, 1 }; bool result = instance.Sorted(array, 0); Assert.False(result); }
[Fact] public void TestArrayWithDuplicatesReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { 1, 2, 2, 3, 4 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestArrayWithAllSameElementsReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { 5, 5, 5, 5, 5 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestEmptyArrayReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestArrayWithNegativeNumbersSortedReturnsTrue() { var instance = new Method_id_496(); int[] array = new int[] { -5, -3, -1, 0, 2 }; bool result = instance.Sorted(array, 0); Assert.True(result); }
[Fact] public void TestArrayWithNegativeNumbersUnsortedReturnsFalse() { var instance = new Method_id_496(); int[] array = new int[] { -1, -5, 0, 2 }; bool result = instance.Sorted(array, 0); Assert.False(result); }

    }
}
