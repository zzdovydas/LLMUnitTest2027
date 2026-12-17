using Xunit;

namespace focal.Tests
{
    public class Method_id_496Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsTrue() { int[] array = new int[0]; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); bool result = instance.Sorted(array, startingPoint); Assert.True(result); }
[Fact] public void TestUnsortedArrayReturnsFalse() { int[] array = new int[] { 3, 1, 2 }; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); bool result = instance.Sorted(array, startingPoint); Assert.False(result); }
[Fact] public void TestSortedArrayReturnsTrue() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); bool result = instance.Sorted(array, startingPoint); Assert.True(result); }
[Fact] public void TestSingleElementArrayReturnsTrue() { int[] array = new int[] { 42 }; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); bool result = instance.Sorted(array, startingPoint); Assert.True(result); }
[Fact] public void TestArrayWithDuplicatesReturnsTrue() { int[] array = new int[] { 1, 2, 2, 3 }; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); bool result = instance.Sorted(array, startingPoint); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] array = null; int startingPoint = 0; Method_id_496 instance = new Method_id_496(); Assert.Throws<System.NullReferenceException>(() => instance.Sorted(array, startingPoint)); }

    }
}
