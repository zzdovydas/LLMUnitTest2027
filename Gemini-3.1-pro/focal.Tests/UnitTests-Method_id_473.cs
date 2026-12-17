using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ArrayWithAllZerosReturnsFalse() { var obj = new Method_id_473(); int[] input = new int[] { 0, 0, 0 }; bool result = obj.ContainsALadders(input); Assert.False(result); }
[Fact] public void ArrayWithNonZeroElementsReturnsTrue() { var obj = new Method_id_473(); int[] input = new int[] { 0, 1, 0 }; bool result = obj.ContainsALadders(input); Assert.True(result); }
[Fact] public void ArrayWithOnlyNonZeroElementsReturnsTrue() { var obj = new Method_id_473(); int[] input = new int[] { 5, -3, 8 }; bool result = obj.ContainsALadders(input); Assert.True(result); }
[Fact] public void EmptyArrayReturnsFalse() { var obj = new Method_id_473(); int[] input = new int[0]; bool result = obj.ContainsALadders(input); Assert.False(result); }
[Fact] public void NullArrayThrowsNullReferenceException() { var obj = new Method_id_473(); int[] input = null; Assert.Throws<NullReferenceException>(() => obj.ContainsALadders(input)); }

    }
}
