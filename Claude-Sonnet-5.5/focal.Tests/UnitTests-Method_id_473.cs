using Xunit;

namespace focal.Tests
{
    public class Method_id_473Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsFalse() { var instance = new Method_id_473(); var result = instance.ContainsALadders(new int[0]); Assert.False(result); }
[Fact] public void TestAllZerosReturnsFalse() { var instance = new Method_id_473(); var result = instance.ContainsALadders(new int[] { 0, 0, 0 }); Assert.False(result); }
[Fact] public void TestFirstElementNonZeroReturnsTrue() { var instance = new Method_id_473(); var result = instance.ContainsALadders(new int[] { 1, 0, 0 }); Assert.True(result); }
[Fact] public void TestLastElementNonZeroReturnsTrue() { var instance = new Method_id_473(); var result = instance.ContainsALadders(new int[] { 0, 0, 5 }); Assert.True(result); }
[Fact] public void TestNegativeElementReturnsTrue() { var instance = new Method_id_473(); var result = instance.ContainsALadders(new int[] { 0, -3, 0 }); Assert.True(result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_473(); Assert.Throws<NullReferenceException>(() => instance.ContainsALadders(null)); }

    }
}
