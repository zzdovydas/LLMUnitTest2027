using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestContainsNonZeroElementReturnsTrue() { Method_id_473 instance = new Method_id_473(); int[] array = { 0, 1, 0 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] public void TestContainsOnlyZeroElementsReturnsFalse() { Method_id_473 instance = new Method_id_473(); int[] array = { 0, 0, 0 }; bool result = instance.ContainsALadders(array); Assert.False(result); }
[Fact] public void TestEmptyArrayReturnsFalse() { Method_id_473 instance = new Method_id_473(); int[] array = new int[0]; bool result = instance.ContainsALadders(array); Assert.False(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Method_id_473 instance = new Method_id_473(); int[] array = null; Assert.Throws<System.NullReferenceException>(() => instance.ContainsALadders(array)); }
[Fact] public void TestFirstElementNonZeroReturnsTrue() { Method_id_473 instance = new Method_id_473(); int[] array = { 5, 0, 0 }; bool result = instance.ContainsALadders(array); Assert.True(result); }
[Fact] public void TestLastElementNonZeroReturnsTrue() { Method_id_473 instance = new Method_id_473(); int[] array = { 0, 0, 10 }; bool result = instance.ContainsALadders(array); Assert.True(result); }

    }
}
